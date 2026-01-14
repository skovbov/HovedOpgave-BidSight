// Map interaction functions
window.addMarkerWithCallback = function(dotNetRef, lat, lng, resourceId) {
    if (window.bidSightMap) {
        var marker = L.marker([lat, lng])
            .addTo(window.bidSightMap)
            .bindPopup(resourceId);
        
        marker.resourceId = resourceId;
        
        marker.on('click', function() {
            // Call C# method when marker is clicked
            dotNetRef.invokeMethodAsync('OnResourceMarkerClicked', resourceId);
        });
        
        window.bidSightMarkers.push(marker);
    }
};

