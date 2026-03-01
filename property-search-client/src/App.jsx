import React, { useState, useEffect } from 'react';
import SearchBar from './components/SearchBar';
import PropertyList from './components/PropertyList';
import { getProperties } from './api';
import './App.css';

function App() {
  const [properties, setProperties] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchProperties = async (filters = {}) => {
    setLoading(true);
    setError(null);
    try {
      // Default to Bangalore if no city is selected, matching initial state of SearchBar
      if (!filters.city) filters.city = 'Bangalore';

      const data = await getProperties(filters);
      setProperties(data);
    } catch (err) {
      setError('Failed to fetch properties. Please try again later.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchProperties();
  }, []);

  return (
    <div className="App">
      <header className="App-header">
        <h1>Property Search</h1>
      </header>
      <main>
        <SearchBar onSearch={fetchProperties} />
        {loading && <div className="loading">Loading properties...</div>}
        {error && <div className="error">{error}</div>}
        {!loading && !error && <PropertyList properties={properties} />}
      </main>
    </div>
  );
}

export default App;
