import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import Table from './Table';
import { selectAssignmentsList, selectAssignmentsLoading, selectAssignmentsError } from './assignmentsSelector';
import { selectAssignmentsTextBoxAssignmentFilter } from './assignmentsMultiPurposeTextBoxSelector';
import { FETCH_ASSIGNMENTS_REQUEST } from './constants';
import AssignmentsMultiPurposeTextBox from './AssignmentsMultiPurposeTextBox';
import './assignments.scss';

const AssignmentsPage = () => {
    const dispatch = useDispatch();

    const assignments = useSelector(selectAssignmentsList);
    const isLoading = useSelector(selectAssignmentsLoading);
    const assignmentFilter = useSelector(selectAssignmentsTextBoxAssignmentFilter);
    const error = useSelector(selectAssignmentsError);

    useEffect(() => {
        document.title = 'Assignments | Wealth AI Sandbox';
    }, []);

    useEffect(() => {
        dispatch({
            type: FETCH_ASSIGNMENTS_REQUEST,
            payload: assignmentFilter,
        });
    }, [dispatch, assignmentFilter]);

    return (
        <div className="assignments-page">
            <header className="assignments-header">
                <h2>Assignments</h2>
                <AssignmentsMultiPurposeTextBox />
            </header>
            <main className="assignments-content">
                {isLoading && <div role="status">Loading assignments...</div>}
                {!isLoading && error && <div role="alert">{error}</div>}
                {!isLoading && !error && <Table data={assignments} />}
            </main>
        </div>
    );
};

export default AssignmentsPage;