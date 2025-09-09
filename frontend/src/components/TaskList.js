import React, { useEffect, useState } from 'react';

function TaskList() {
  const [tasks, setTasks] = useState([]);

  useEffect(() => {
    fetch('http://localhost:5000/graphql', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ query: `{ getAllTasks { id title description status } }` }),
    })
      .then(res => res.json())
      .then(result => setTasks(result.data.getAllTasks));
  }, []);

  const toggleStatus = (id, status) => {
    fetch('http://localhost:5000/graphql', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        query: `mutation { updateTaskStatus(id:${id}, status:"${status}") { id title status } }`
      }),
    })
      .then(() => setTasks(tasks.map(t => t.id === id ? { ...t, status } : t)));
  };

  return (
    <ul>
      {tasks.map(task => (
        <li key={task.id}>
          <strong>{task.title}</strong> - {task.status}
          <button onClick={() => toggleStatus(task.id, task.status === 'Pending' ? 'Completed' : 'Pending')}>
            Toggle
          </button>
        </li>
      ))}
    </ul>
  );
}

export default TaskList;