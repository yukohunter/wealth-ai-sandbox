import axios from 'axios';

export const fetchApiAssignments = async (filter, signal) => {
    const response = await axios.get('/api/assignments/search', { params: filter, signal });
    return response.data;
};

export const routeUserIntent = async (freeText, signal) => {
    const response = await axios.post('/api/intentRouter/route', { freeText }, { signal });
    return response.data;
};