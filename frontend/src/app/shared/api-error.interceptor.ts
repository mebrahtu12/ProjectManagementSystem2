import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

/**
 * Normalizes every API error to { message } with an appropriate,
 * human-readable message, so all pages display the right error.
 */
export const apiErrorInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) return throwError(() => error);
      const body = error.error as Record<string, unknown> | string | null;
      let message = '';
      if (typeof body === 'string' && body.trim()) message = body;
      else if (body && typeof body === 'object') {
        const errors = body['errors'] as Record<string, string[]> | undefined;
        if (errors && typeof errors === 'object') {
          const first = Object.values(errors).flat().filter(Boolean);
          if (first.length) message = first.join(' ');
        }
        if (!message && typeof body['detail'] === 'string') message = body['detail'];
        if (!message && typeof body['message'] === 'string') message = body['message'];
        if (!message && typeof body['title'] === 'string' && error.status !== 400) message = body['title'];
      }
      if (!message) {
        switch (error.status) {
          case 0: message = 'Cannot reach the server. Check the backend is running, then try again.'; break;
          case 400: message = 'Some details are not valid. Check the form and try again.'; break;
          case 401: message = 'Your session expired or you are not signed in. Please sign in again.'; break;
          case 403: message = 'You do not have permission to do this.'; break;
          case 404: message = 'The item you asked for was not found. It may have been deleted.'; break;
          case 409: message = 'This conflicts with existing data. It may already exist.'; break;
          case 422: message = 'The details could not be processed. Check them and try again.'; break;
          default: message = error.status >= 500
            ? 'Server error. Please try again in a moment.'
            : 'The request failed. Please try again.';
        }
      }
      return throwError(() => new HttpErrorResponse({
        error: { ...(typeof body === 'object' && body ? body : {}), message },
        headers: error.headers,
        status: error.status,
        statusText: error.statusText,
        url: error.url ?? undefined,
      }));
    }),
  );
