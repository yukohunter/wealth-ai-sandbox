const Table = ({ data }) => {
    if (!data || data.length === 0) {
        return <p>No assignments match your current filter.</p>;
    }

    return (
        <div className="table-container">
            <table className="assignments-table">
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Type</th>
                        <th>Custodian</th>
                        <th>Program</th>
                        <th>Strategy</th>
                        <th>Monitor Status</th>
                    </tr>
                </thead>
                <tbody>
                    {data.map((item) => (
                        <tr key={item.id}>
                            <td>{item.name}</td>
                            <td>{item.type}</td>
                            <td>{item.custodian}</td>
                            <td>{item.program}</td>
                            <td>{item.strategy}</td>
                            <td>
                                <span className={`status-badge ${item.monitorStatus?.toLowerCase().replace(/\s+/g, '-') ?? ''}`}>
                                    {item.monitorStatus}
                                </span>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default Table;