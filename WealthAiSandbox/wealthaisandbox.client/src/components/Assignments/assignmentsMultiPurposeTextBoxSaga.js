import { call, put, takeLatest, cancelled } from 'redux-saga/effects';
import { routeUserIntent } from '../../proxies/api';
import {
    FETCH_ASSIGNMENTS_INTENT_SUCCESS,
    FETCH_ASSIGNMENTS_INTENT_FAILURE,
    FETCH_ASSIGNMENTS_INTENT_REQUEST,
} from './constants';
import { isRequestCanceled, handleApiError } from '../../utils/errorHandling';

function* handleRouteUserIntent(action) {
    const abortController = new AbortController();
    try {
        const data = yield call(routeUserIntent, action.payload, abortController.signal);
        yield put({ type: FETCH_ASSIGNMENTS_INTENT_SUCCESS, payload: data });
    } catch (error) {
        if (isRequestCanceled(error)) return;

        const displayMessage = handleApiError(error, 'Route Intent API Error');
        yield put({ type: FETCH_ASSIGNMENTS_INTENT_FAILURE, error: displayMessage });
    } finally {
        if (yield cancelled()) {
            abortController.abort();
        }
    }
}

export function* assignmentsMultiPurposeTextBoxSaga() {
    yield takeLatest(FETCH_ASSIGNMENTS_INTENT_REQUEST, handleRouteUserIntent);
}