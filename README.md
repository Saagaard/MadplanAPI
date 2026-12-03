Setup Guide

Prerequisites:
* MongoDB + MongoDB Compass
* Docker Desktop

How to set up the database:
* Open up MongoDB Compass
* Make a new connection with the URI 'mongodb://localhost:27017'
* Create a new Database called 'MadplanDB'
* Make a new collection called 'Dish' in the 'MadplanDB' database
* Import the 'Dish.json' file into the collection (The file is found in this github project)

How to set up the API:
* Open Docker Desktop
* Go into the root directory of the project and type the following into the console: 'docker build -t madplan-api -f MadplanAPI/Dockerfile .'
* Go into Images in Docker Desktop, and press Run on 'madplan-api'
* When prompted, press 'Optional settings'
* Type in '8080' as the first port
* In 'Environment Variables', enter the following variables and values (Environment Variable - Value):
* ASPNETCORE_ENVIRONMENT - Development
* MadplanDB__ConnectionString - mongodb://host.docker.internal:27017
* Press 'Run'

API documentation with Swagger can be found on URL:
http://localhost:8080/swagger/index.html
