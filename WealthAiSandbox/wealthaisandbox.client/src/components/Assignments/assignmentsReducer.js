import { FETCH_ASSIGNMENTS_REQUEST, FETCH_ASSIGNMENTS_SUCCESS, FETCH_ASSIGNMENTS_FAILURE } from './constants';

const initialState = {
    items: [],
    isLoading: false,
    error: null,
}

export default function assignmentsReducer(state = initialState, action) {
    switch (action.type) {
        case FETCH_ASSIGNMENTS_REQUEST:
            return {
                ...state,
                isLoading: true,
                error: null,
            };

        case FETCH_ASSIGNMENTS_SUCCESS:
            return {
                ...state,
                items: action.payload,
                isLoading: false,
            };

        case FETCH_ASSIGNMENTS_FAILURE:
            return {
                ...state,
                isLoading: false,
                error: action.error,
            };

        default:
            return state;
    }
}