import React from 'react';
import { Provider, defaultTheme } from '@adobe/react-spectrum';
import TaskList from './components/TaskList';
import TaskForm from './components/TaskForm';

function App() {
  return (
    <Provider theme={defaultTheme}>
      <h1>To-Do List</h1>
      <TaskForm />
      <TaskList />
    </Provider>
  );
}

export default App;