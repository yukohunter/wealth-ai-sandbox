import {
    FETCH_ASSIGNMENTS_INTENT_SUCCESS, FETCH_ASSIGNMENTS_INTENT_FAILURE, FETCH_ASSIGNMENTS_INTENT_REQUEST,
    NAVIGATE_REQUEST, CLEAR_ASSIGNMENTS_INPUT_TEXT_REQUEST, SPEECH_RECOGNITION_NOT_SUPPORTED,
} from './constants';

const initialState = {
    intentRouterResult: {
        assignmentFilter: null,
        routeType: '',
        targetUrl: '',
    },
    inputText: '',
    isLoading: false,
    error: null,
};

export default function assignmentsMultiPurposeTextBoxReducer(state = initialState, action) {
    switch (action.type) {
        case FETCH_ASSIGNMENTS_INTENT_REQUEST:
            return {
                ...state,
                isLoading: true,
                inputText: action.payload,
                error: null,
            };

        case FETCH_ASSIGNMENTS_INTENT_SUCCESS:
            return {
                ...state,
                intentRouterResult: action.payload,
                isLoading: false,
            };

        case FETCH_ASSIGNMENTS_INTENT_FAILURE:
            return {
                ...state,
                isLoading: false,
                intentRouterResult: initialState.intentRouterResult,
                error: action.error,
            };

        case NAVIGATE_REQUEST:
            return {
                ...state,
                inputText: '',
                intentRouterResult: {
                   ...state.intentRouterResult,
                   targetUrl: '',
                },
                isLoading: false,
                error: null,
            };

        case CLEAR_ASSIGNMENTS_INPUT_TEXT_REQUEST:
            return {
                ...state,
                inputText: '',
                intentRouterResult: initialState.intentRouterResult,
                isLoading: false,
                error: null,
            };

        case SPEECH_RECOGNITION_NOT_SUPPORTED:
            return {
                ...state,
                isLoading: false,
                error: 'Your browser does not support Speech Recognition.',
            };

        default:
            return state;
    }
}