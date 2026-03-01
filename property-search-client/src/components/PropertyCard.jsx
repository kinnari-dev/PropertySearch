import React from 'react';
import './PropertyCard.css';

const PropertyCard = ({ property }) => {
    return (
        <div className="property-card">
            <div className="property-image">
                <img src={property.imageUrl} alt={property.title} />
                <span className="property-tag">{property.type}</span>
            </div>
            <div className="property-details">
                <h3>{property.title}</h3>
                <p className="property-price">₹ {property.price.toLocaleString('en-IN')}</p>
                <div className="property-meta">
                    <span>{property.bedrooms} BHK</span>
                    <span>{property.area}</span>
                    <span>{property.propertyType}</span>
                </div>
                <p className="property-location">{property.city}</p>
                <p className="property-desc">{property.description}</p>
                <button className="contact-btn">Contact Owner</button>
            </div>
        </div>
    );
};

export default PropertyCard;
