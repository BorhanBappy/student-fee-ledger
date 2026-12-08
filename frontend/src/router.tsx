import { createBrowserRouter, Navigate } from 'react-router';
import { Layout } from './components/Layout';
import { NotFound, RouteError } from './components/RouteError';
import { AdmissionPage } from './features/admission/AdmissionPage';
import { SetupPage } from './features/setup/SetupPage';
import { StudentDetailsPage } from './features/student-details/StudentDetailsPage';
import { StudentListPage } from './features/students/StudentListPage';

export const router = createBrowserRouter([
  {
    element: <Layout />,
    errorElement: <RouteError />,
    children: [
      {
        // A failing screen shows its error below the header, so the navigation still works.
        errorElement: <RouteError />,
        children: [
          { index: true, element: <Navigate to="/students" replace /> },
          { path: 'setup', element: <SetupPage /> },
          { path: 'admission', element: <AdmissionPage /> },
          { path: 'students', element: <StudentListPage /> },
          { path: 'students/:studentId', element: <StudentDetailsPage /> },
          { path: '*', element: <NotFound /> },
        ],
      },
    ],
  },
]);
