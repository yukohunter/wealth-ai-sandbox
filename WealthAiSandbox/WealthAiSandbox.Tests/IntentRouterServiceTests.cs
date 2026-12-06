using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using WealthAiSandbox.Server.Interfaces.Services;
using WealthAiSandbox.Server.Models.Assignments;
using WealthAiSandbox.Server.Models.IntentRouting;
using WealthAiSandbox.Server.Services;

namespace WealthAiSandbox.Tests
{
    public class IntentRouterServiceTests
    {
        private readonly IEmbeddingVectorService _embeddingService = Substitute.For<IEmbeddingVectorService>();
        private readonly IFreeTextParseService _freeTextParseService = Substitute.For<IFreeTextParseService>();
        private readonly IntentRouterService _sut; // System Under Test
        private const string FallbackUrl = "/not-found";
        private static readonly float[] FakeVector = [0.1f, 0.2f];

        public IntentRouterServiceTests()
        {
            _sut = new IntentRouterService(
                _embeddingService,
                _freeTextParseService,
                NullLogger<IntentRouterService>.Instance);
        }

        [Fact]
        public async Task RouteUserIntentAsync_WithFilterKeyword_UsesFastPathWithoutCallingEmbeddingApi()
        {
            // Arrange
            var input = "filter by Schwab";
            var expectedFilter = new AssignmentFilter { Custodian = "Schwab" };

            _freeTextParseService.GetAssignmentFilterByFreeTextAsync(input, Arg.Any<CancellationToken>())
                .Returns(expectedFilter);

            // Act
            var result = await _sut.RouteUserIntentAsync(input);

            // Assert
            Assert.Equal("Filter", result.RouteType);
            Assert.Equal("Schwab", result.AssignmentFilter?.Custodian);
            await _embeddingService.DidNotReceive().GetEmbeddingVectorAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task RouteUserIntentAsync_WithNavigationKeyword_UsesFastPathWithoutSampling()
        {
            // Arrange
            var input = "Where do I create a 401K plan?";
            var sampleItem = CreateVectorItem(1, EmbeddingItemType.NavigationLink, isSample: true);
            var targetLink = CreateVectorItem(2, EmbeddingItemType.NavigationLink, isSample: false, "/plans/create");

            SetupEmbeddings(input, sampleItem, targetLink);

            // Fast-path 2: Navigation
            _embeddingService.FindBestMatch(
                    Arg.Is<IEnumerable<IntentVectorItem>>(items => items.Any() && items.All(i => !i.IsSample)),
                    FakeVector)
                .Returns(targetLink);

            // Act
            var result = await _sut.RouteUserIntentAsync(input);

            // Assert
            Assert.Equal("Navigation", result.RouteType);
            Assert.Equal("/plans/create", result.TargetUrl);
            await _freeTextParseService.DidNotReceive().GetAssignmentFilterByFreeTextAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
            _embeddingService.DidNotReceive().FindBestMatch(
                Arg.Is<IEnumerable<IntentVectorItem>>(items => items.Any() && items.All(i => i.IsSample)),
                FakeVector);
        }

        [Fact]
        public async Task RouteUserIntentAsync_WhenSemanticMatchIsNavigation_ResolvesTargetUrl()
        {
            // Arrange
            var input = "create a retirement plan";
            var sampleItem = CreateVectorItem(1, EmbeddingItemType.NavigationLink, isSample: true);
            var targetLink = CreateVectorItem(2, EmbeddingItemType.NavigationLink, isSample: false, "/plans/create");

            SetupEmbeddings(input, sampleItem, targetLink);

            // Stage 1: Sample match -> NavigationLink
            _embeddingService.FindBestMatch(
                    Arg.Is<IEnumerable<IntentVectorItem>>(items => items.Any() && items.All(i => i.IsSample)),
                    FakeVector)
                .Returns(sampleItem);

            // Stage 2: Candidate link match -> /plans/create
            _embeddingService.FindBestMatch(
                    Arg.Is<IEnumerable<IntentVectorItem>>(items => items.Any() && items.All(i => !i.IsSample)),
                    FakeVector)
                .Returns(targetLink);

            // Act
            var result = await _sut.RouteUserIntentAsync(input);

            // Assert
            Assert.Equal("Navigation", result.RouteType);
            Assert.Equal("/plans/create", result.TargetUrl);
        }

        [Fact]
        public async Task RouteUserIntentAsync_WhenSemanticMatchIsFilter_ResolvesFilter()
        {
            // Arrange
            var input = "show me schwab accounts";
            var expectedFilter = new AssignmentFilter { Custodian = "schwab" };
            var sampleItem = CreateVectorItem(1, EmbeddingItemType.AssignmentsFilter, isSample: true);

            SetupEmbeddings(input, sampleItem);

            // Stage 1: Sample match -> Filter
            _embeddingService.FindBestMatch(
                    Arg.Is<IEnumerable<IntentVectorItem>>(items => items.Any() && items.All(i => i.IsSample)),
                    FakeVector)
                .Returns(sampleItem);

            _freeTextParseService.GetAssignmentFilterByFreeTextAsync(input, Arg.Any<CancellationToken>())
                .Returns(expectedFilter);

            // Act
            var result = await _sut.RouteUserIntentAsync(input);

            // Assert
            Assert.Equal("Filter", result.RouteType);
            Assert.Same(expectedFilter, result.AssignmentFilter);
            _embeddingService.DidNotReceive().FindBestMatch(
                Arg.Is<IEnumerable<IntentVectorItem>>(items => items.Any() && items.All(i => !i.IsSample)),
                FakeVector);
        }

        [Fact]
        public async Task RouteUserIntentAsync_WhenBelowConfidenceThreshold_ReturnsFallback()
        {
            // Arrange
            var input = "asdf";

            SetupEmbeddings(input, []);

            _embeddingService.FindBestMatch(Arg.Any<IEnumerable<IntentVectorItem>>(), FakeVector)
                .Returns((IntentVectorItem?)null); // Simulates score below threshold

            // Act
            var result = await _sut.RouteUserIntentAsync(input);

            // Assert
            Assert.Equal(FallbackUrl, result.TargetUrl);
        }

        [Fact]
        public async Task RouteUserIntentAsync_WhenEmbeddingServiceReturnsNull_ReturnsFallback()
        {
            // Arrange
            _embeddingService.GetEmbeddingVectorAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns((float[]?)null);

            // Act
            var result = await _sut.RouteUserIntentAsync("test input");

            // Assert
            Assert.Equal(FallbackUrl, result.TargetUrl);
            await _embeddingService.DidNotReceive().GetAllVectorItemsAsync(Arg.Any<CancellationToken>());
        }

        private static IntentVectorItem CreateVectorItem(
            int id,
            EmbeddingItemType type,
            bool isSample,
            string targetUrl = "") => new()
            {
                Id = id,
                TypeId = (int)type,
                IsSample = isSample,
                VectorBinary = [0x01, 0x02],
                TargetUrl = targetUrl,
                Text = string.Empty
            };

        private void SetupEmbeddings(string input, params IntentVectorItem[] items)
        {
            _embeddingService.GetEmbeddingVectorAsync(input, Arg.Any<CancellationToken>()).Returns(FakeVector);
            _embeddingService.GetAllVectorItemsAsync(Arg.Any<CancellationToken>()).Returns(items);
        }
    }
}