using Dapper;
using System.Data;
using WealthAiSandbox.Server.Interfaces.Repositories;
using WealthAiSandbox.Server.Models.Assignments;

namespace WealthAiSandbox.Server.Repositories
{
    public class AssignmentRepository(IDbConnectionFactory connectionFactory) : IAssignmentRepository
    {
        public async Task<IEnumerable<AssignmentDto>> GetAssignmentsAsync(AssignmentFilter filter,
            CancellationToken cancellationToken = default)
        {
            var sql = $"""
                SELECT 
                    a.Id,
                    CASE
                       WHEN p.Id IS NULL THEN 'Account'
                       ELSE 'Portfolio'
                    END AS Type,
                    COALESCE(p.Name, acc.Name) AS Name,
                    COALESCE(c.Name, port_cust.CustodianName, '') AS Custodian,
                    COALESCE(prog.Name, '') AS Program,
                    COALESCE(strat.Name, '') AS Strategy,
                    ms.Name AS MonitorStatus
                FROM dbo.Assignments a
                LEFT JOIN dbo.Portfolios p ON a.PortfolioId = p.Id
                LEFT JOIN dbo.Accounts acc ON a.AccountId = acc.Id
                LEFT JOIN dbo.Custodians c ON acc.CustodianId = c.Id
                LEFT JOIN dbo.Programs prog ON a.ProgramId = prog.Id
                LEFT JOIN dbo.Strategies strat ON a.StrategyId = strat.Id
                LEFT JOIN dbo.MonitorStatuses ms ON a.MonitorStatusId = ms.Id
                OUTER APPLY (
                   SELECT 
                      CASE 
                         WHEN COUNT(DISTINCT sub_c.Id) = 1 THEN MAX(sub_c.Name)
                         WHEN COUNT(DISTINCT sub_c.Id) > 1 THEN 'Multiple'
                         ELSE ''
                      END AS CustodianName
                   FROM dbo.PortfolioAccounts pa
                   INNER JOIN dbo.Accounts sub_acc ON pa.AccountId = sub_acc.Id
                   INNER JOIN dbo.Custodians sub_c ON sub_acc.CustodianId = sub_c.Id
                   WHERE pa.PortfolioId = a.PortfolioId
                      AND a.AccountId IS NULL -- Only run this lookup if it is not a direct account assignment
                ) port_cust
                {GetAssignmentsWhereClause(filter)};
               """;

            var command = new CommandDefinition(
               commandText: sql,
               parameters: filter,
               cancellationToken: cancellationToken
            );

            using IDbConnection connection = connectionFactory.CreateConnection();
            return await connection.QueryAsync<AssignmentDto>(command);
        }

        private static string GetAssignmentsWhereClause(AssignmentFilter filter)
        {
            var conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                if (filter.Type.Contains("account", StringComparison.OrdinalIgnoreCase))
                {
                    conditions.Add("acc.Id IS NOT NULL");
                }
                else if (filter.Type.Contains("portfolio", StringComparison.OrdinalIgnoreCase))
                {
                    conditions.Add("p.Id IS NOT NULL");
                }
            }

            if (!string.IsNullOrWhiteSpace(filter.AccountName))
            {
                conditions.Add("acc.Name LIKE '%' + @AccountName + '%'");
            }

            if (!string.IsNullOrWhiteSpace(filter.PortfolioName))
            {
                conditions.Add("p.Name LIKE '%' + @PortfolioName + '%'");
            }

            if (!string.IsNullOrWhiteSpace(filter.Custodian))
            {
                conditions.Add("""
                    ((a.AccountId IS NOT NULL AND c.Name LIKE '%' + @Custodian + '%') OR (a.PortfolioId IS NOT NULL AND EXISTS (
                       SELECT 1 FROM dbo.PortfolioAccounts pa
                       INNER JOIN dbo.Accounts sub_acc ON pa.AccountId = sub_acc.Id
                       INNER JOIN dbo.Custodians sub_c ON sub_acc.CustodianId = sub_c.Id
                       WHERE pa.PortfolioId = a.PortfolioId AND sub_c.Name LIKE '%' + @Custodian + '%'
                    )))
                    """);
            }

            if (!string.IsNullOrWhiteSpace(filter.Program))
            {
                conditions.Add("prog.Name LIKE '%' + @Program + '%'");
            }

            if (!string.IsNullOrWhiteSpace(filter.Strategy))
            {
                conditions.Add("strat.Name LIKE '%' + @Strategy + '%'");
            }

            if (!string.IsNullOrWhiteSpace(filter.MonitorStatus))
            {
                conditions.Add("ms.Name = @MonitorStatus");
            }

            return conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : string.Empty;
        }
    }
}
