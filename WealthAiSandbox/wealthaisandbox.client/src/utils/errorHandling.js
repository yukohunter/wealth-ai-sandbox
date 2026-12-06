export const isRequestCanceled = (error) => error?.code === 'ERR_CANCELED';

export const handleApiError = (error, context, fallbackMessage) => {
    logError(error, context);
    return extractDisplayErrorMessage(error, fallbackMessage);
};

const logError = (error, context = 'API Error') => {
    if (error.response?.status !== 400) {
        if (import.meta.env.DEV) {
            console.error(`${context}:`, error);
        }
        // In production, forward errors to a centralized monitoring service
    }
};

const extractDisplayErrorMessage = (
    error,
    fallbackMessage = 'Something went wrong. Please try again later.'
) => {
    const apiErrors = error.response?.data?.errors;
    const validationMessage = apiErrors
        ? Object.values(apiErrors).flat().join(' ')
        : null;
    return validationMessage || fallbackMessage;
};