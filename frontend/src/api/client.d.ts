import type { AxiosInstance } from 'axios';

export const apiClient: AxiosInstance;
export function getApiErrorMessage(error: unknown, fallback?: string): string;
