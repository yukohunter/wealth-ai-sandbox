import { all, fork } from 'redux-saga/effects';
import { assignmentsSaga } from '../components/Assignments/assignmentsSaga';
import { assignmentsMultiPurposeTextBoxSaga } from '../components/Assignments/assignmentsMultiPurposeTextBoxSaga';

export default function* rootSaga() {
    yield all([
        fork(assignmentsSaga),
        fork(assignmentsMultiPurposeTextBoxSaga),
    ]);
}