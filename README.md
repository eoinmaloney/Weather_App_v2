# Weather_App_v2

## Main Page Layout & Preparations for Other Tabs
10/12/26
- Created initial commit
- Created the foundation layout of the main page
- Allowed for restructuring of layout for mobile and desktop adaptability by using SizeChanged event
- Created the first tab page to prepare for others

16/12/26
- Began on API deserialisation
- Created a class for a city and a list of five cities
- Created classes that match the API JSON keys
- Turned values that could be missing into null-able types
- Requested the forecast for the first city in the list
- Turned the response into objects
- Error handled no internet connection
- Saved forecasts with the time they were retrieved
- Re-use save forecasts instead of downloading again
- Displayed the current weather values for Dublin as a starter test w/ context binding
- Displayed several upcoming days max temp (Will add other values later) w/ context binding
- Added credit for API and my own name as the creator of the project
