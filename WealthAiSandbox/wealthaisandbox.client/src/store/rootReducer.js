import { combineReducers } from 'redux';
import assignmentsReducer from '../components/Assignments/assignmentsReducer';
import assignmentsMultiPurposeTextBoxReducer from '../components/Assignments/assignmentsMultiPurposeTextBoxReducer';

const assignmentsGroupReducer = combineReducers({
    multiPurposeTextBox: assignmentsMultiPurposeTextBoxReducer,
    assignments: assignmentsReducer
});

const rootReducer = combineReducers({
    assignments: assignmentsGroupReducer,
});

export default rootReducer;