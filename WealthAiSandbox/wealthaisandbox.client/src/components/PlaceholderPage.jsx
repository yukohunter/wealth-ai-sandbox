import { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { ROUTE_ASSIGNMENTS } from './constants';
import './placeholderPage.scss';

const PlaceholderPage = ({
    title,
    description = 'Semantic AI routing successfully directed you to this workspace.'
}) => {
    useEffect(() => {
        document.title = `${title} | Wealth AI Sandbox`;
    }, [title]);

    return (
        <div className="placeholder-page">
            <div className="placeholder-card">
                <span className="route-badge">AI Routed Workspace</span>
                <h2>{title}</h2>
                <p className="description">{description}</p>
                <Link to={ROUTE_ASSIGNMENTS} className="back-button">
                    ← Back to Assignments
                </Link>
            </div>
        </div>
    );
};

export default PlaceholderPage;