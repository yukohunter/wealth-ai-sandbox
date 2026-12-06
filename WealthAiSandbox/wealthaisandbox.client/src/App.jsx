import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';

import AssignmentsPage from './components/Assignments/AssignmentsPage.jsx';
import PlaceholderPage from './components/PlaceholderPage.jsx';
import {
    ROUTE_ASSIGNMENTS,
    ROUTE_FALLBACK,
    ROUTE_ASSIGNMENTS_ERRORS,
    ROUTE_CREATE_PLAN,
    ROUTE_CUSTODIAN_SETTINGS,
} from './components/constants';

export default function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path={ROUTE_ASSIGNMENTS} element={<AssignmentsPage />} />
                <Route
                    path={ROUTE_ASSIGNMENTS_ERRORS}
                    element={<PlaceholderPage title="Fix Assignments Monitor Errors" />}
                />
                <Route
                    path={ROUTE_CREATE_PLAN}
                    element={<PlaceholderPage title="Create New 401K Allocation Plan" />}
                />
                <Route
                    path={ROUTE_CUSTODIAN_SETTINGS}
                    element={<PlaceholderPage title="Account Custodian Settings" />}
                />
                <Route
                    path={ROUTE_FALLBACK}
                    element={
                        <PlaceholderPage
                            title="We couldn't find a match"
                            description={"We didn't quite understand your request.\nTry describing the page you want to visit or how you'd like to filter assignments."}
                        />
                    }
                />
                <Route
                    path="*"
                    element={<Navigate to={ROUTE_FALLBACK} replace />}
                />
            </Routes>
        </BrowserRouter>
    );
}