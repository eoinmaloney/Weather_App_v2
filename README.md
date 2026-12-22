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

17/12/26
- Restyled the main page to look a lot more appealing
- Added a loading indicator for when user has no internet connection as well as while waiting for API response

18/12/26
- Changed Time object in WeatherResponse data type to List<DateTime> so the app displays short form day names instead of "Day       x" placeholder
- Converted weather codes into their string formats as displayed in the open metro documentation
- Displayed units beside Wind speed, precipitation & humidity labels
- Displayed Icon to reflect shown weather on main page
- Displayed the cities from Cities.CitiesList as cards on the locations page
- Saved the selected city in preferences and goes back to main page after selection
- Added FavouritesService to load/save favourite city names as JSON in the app data folder
- Handled missing file without crashing
- Added star buttons on the locations page to add location to favourites (Not removable yet)

19/12/26
- Created buttons that display on main page for favourites which display respective cities
- Moved weather loading outside of OnAppearing() to descale it and make it easier to call
- Updated credit to show website link

21/12/26
- Created the compare page allowing users to select two cities and compare their weather

22/12/26
- Created settings page with three unit conversions. Celsius -> Fahrenheit, Kmph -> Mph & Millimeters -> Inches
