import React, { useState } from 'react';
import './SearchBar.css';

const SearchBar = ({ onSearch }) => {
    const [city, setCity] = useState('Bangalore');
    const [type, setType] = useState('');
    const [propertyType, setPropertyType] = useState('');
    const [budget, setBudget] = useState('');

    const handleSearch = () => {
        onSearch({ city, type, propertyType, maxPrice: budget });
    };

    return (
        <div className="search-bar">
            <select value={city} onChange={(e) => setCity(e.target.value)}>
                <option value="Bangalore">Bangalore</option>
                <option value="Mumbai">Mumbai</option>
            </select>

            <select value={type} onChange={(e) => setType(e.target.value)}>
                <option value="">Buy / Rent</option>
                <option value="Buy">Buy</option>
                <option value="Rent">Rent</option>
            </select>

            <select value={propertyType} onChange={(e) => setPropertyType(e.target.value)}>
                <option value="">Property Type</option>
                <option value="Flat">Flat</option>
                <option value="House">House</option>
            </select>

            <select value={budget} onChange={(e) => setBudget(e.target.value)}>
                <option value="">Budget</option>
                <option value="5000000">Up to 50 Lac</option>
                <option value="10000000">Up to 1 Cr</option>
                <option value="15000000">Up to 1.5 Cr</option>
                <option value="20000000">Up to 2 Cr</option>
            </select>

            <button onClick={handleSearch}>Search</button>
        </div>
    );
};

export default SearchBar;
