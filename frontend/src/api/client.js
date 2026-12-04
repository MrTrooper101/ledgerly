import axios from 'axios';

const TOKEN_KEY = 'ledgerly_token';

export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY);
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem(TOKEN_KEY);
      if (window.location.pathname !== '/login') {
        window.location.assign('/login');
      }
    }
    return Promise.reject(error);
  },
);

export function getApiErrorMessage(error, fallback) {
  const problem = error.response?.data;
  if (typeof problem?.detail === 'string') {
    return problem.detail;
  }
  if (typeof problem?.title === 'string') {
    return problem.title;
  }
  if (problem?.errors && typeof problem.errors === 'object') {
    const messages = Object.values(problem.errors).flat();
    if (messages.length > 0) {
      return messages.join(' ');
    }
  }
  return fallback ?? 'Something went wrong. Please try again.';
}
