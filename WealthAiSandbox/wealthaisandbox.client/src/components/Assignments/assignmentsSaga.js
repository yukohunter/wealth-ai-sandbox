import { call, put, takeLatest, delay, cancelled } from 'redux-saga/effects';
import { fetchApiAssignments } from '../../proxies/api';
import {
    FETCH_ASSIGNMENTS_SUCCESS,
    FETCH_ASSIGNMENTS_FAILURE,
    FETCH_ASSIGNMENTS_REQUEST,
} from './constants';
import { isRequestCanceled, handleApiError } from '../../utils/errorHandling';

function* handleFetchAssignments(action) {
    const abortController = new AbortController();
    try {
        for (let attempt = 1; attempt <= 3; attempt++) {
            try {
                const data = yield call(fetchApiAssignments, action.payload, abortController.signal);
                yield put({ type: FETCH_ASSIGNMENTS_SUCCESS, payload: data });
                return;
            } catch (error) {
                if (isRequestCanceled(error)) return;

                const status = error.response?.status;
                if ((status === 502 || status === 503) && attempt < 3) {
                    yield delay(1500);
                    continue;
                }

                const displayMessage = handleApiError(
                    error,
                    'Fetch Assignments API Error',
                    'Could not load assignments. Please try again later.'
                );
                yield put({ type: FETCH_ASSIGNMENTS_FAILURE, error: displayMessage });
                return;
            }
        }
    } finally {
        if (yield cancelled()) {
            abortController.abort();
        }
    }
}

export function* assignmentsSaga() {
    yield takeLatest(FETCH_ASSIGNMENTS_REQUEST, handleFetchAssignments);
}