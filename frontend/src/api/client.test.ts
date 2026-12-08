import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { mockApi } from '../test/render';
import { api, ApiError } from './client';

describe('api client', () => {
  let http: ReturnType<typeof mockApi>;

  beforeEach(() => {
    http = mockApi();
  });

  afterEach(() => http.restore());

  async function failureOf(request: Promise<unknown>) {
    const error = await request.catch((e: unknown) => e);
    expect(error).toBeInstanceOf(ApiError);
    return error as ApiError;
  }

  it('uses the title of a ProblemDetails answer as the message', async () => {
    const request = api.post('/branches', { name: 'Dhanmondi' });
    http.respond(0, 409, { status: 409, title: 'A branch with this name already exists.' });

    const error = await failureOf(request);
    expect(error.message).toBe('A branch with this name already exists.');
    expect(error.status).toBe(409);
  });

  it('explains when the server cannot be reached', async () => {
    const request = api.get('/branches');
    http.failNetwork(0);

    const error = await failureOf(request);
    expect(error.message).toBe('Cannot reach the server. Check that the backend is running.');
    expect(error.status).toBeUndefined();
  });

  it('names the status when the answer has no message', async () => {
    const request = api.get('/branches');
    http.respond(0, 502, '<html>Bad gateway</html>');

    expect((await failureOf(request)).message).toBe('The request failed (HTTP 502).');
  });
});
