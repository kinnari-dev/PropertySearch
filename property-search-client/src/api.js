import axios from 'axios';

const API_URL = 'http://localhost:5078/api';

export const getProperties = async (filters) => {
    try {
        const response = await axios.get(`${API_URL}/properties`, { params: filters });
        return response.data;
    } catch (error) {
        console.error("Error fetching properties:", error);
        throw error;
    }
};
