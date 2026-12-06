export const selectAssignmentsTextBoxLoading = (state) => state.assignments.multiPurposeTextBox.isLoading;
export const selectAssignmentsTextBoxInputText = (state) => state.assignments.multiPurposeTextBox.inputText;
export const selectAssignmentsTextBoxTargetUrl = (state) => state.assignments.multiPurposeTextBox.intentRouterResult?.targetUrl;
export const selectAssignmentsTextBoxAssignmentFilter = (state) => state.assignments.multiPurposeTextBox.intentRouterResult?.assignmentFilter;
export const selectAssignmentsTextBoxError = (state) => state.assignments.multiPurposeTextBox.error;