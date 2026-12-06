export const selectAssignmentsList = (state) => state.assignments.assignments.items;
export const selectAssignmentsLoading = (state) => state.assignments.assignments.isLoading;
export const selectAssignmentsError = (state) => state.assignments.assignments.error;