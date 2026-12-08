import axios, { AxiosError } from 'axios';

/** An error with a message that can be shown to the user as it is. */
export class ApiError extends Error {
  /** The HTTP status, or undefined when the server could not be reached. */
  readonly status: number | undefined;

  constructor(message: string, status?: number) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:8080',
  timeout: 15_000,
});

api.interceptors.response.use(
  (response) => response,
  (error: unknown) => Promise.reject(toApiError(error)),
);

function toApiError(error: unknown): ApiError {
  if (!(error instanceof AxiosError)) {
    return new ApiError('Something went wrong. Please try again.');
  }

  if (error.code === AxiosError.ECONNABORTED || error.code === AxiosError.ETIMEDOUT) {
    return new ApiError('The server did not answer in time. Please try again.');
  }

  if (!error.response) {
    return new ApiError('Cannot reach the server. Check that the backend is running.');
  }

  // The backend sends every error as ProblemDetails, with a readable message in "title".
  const { status, data } = error.response;
  const title = (data as { title?: unknown } | undefined)?.title;
  return new ApiError(typeof title === 'string' && title ? title : `The request failed (HTTP ${status}).`, status);
}

export function errorMessage(error: unknown): string {
  return error instanceof Error ? error.message : 'Something went wrong. Please try again.';
}
