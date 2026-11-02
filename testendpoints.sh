# Get All Users
curl --request GET \
  --url http://localhost:8080/user/ \
  --header 'Authorization: Bearer z+crKD+j6AJbZMhIOK8lx+Iqep+ThycoJn9b1mi9UNk='
  
# Register Endpoint
curl --request POST \
  --url http://localhost:8080/user/register \
  --header 'Content-Type: application/json' \
  --data '{ "username": "testuser", "password": "password" }'
  
# Login Endpoint
curl --request POST \
  --url http://localhost:8080/user/login \
  --header 'Content-Type: application/json' \
  --data '{ "username": "testuser", "password": "password123" }'

TOKEN="<setTokenHere>"

#  Change Password
curl --request PUT \
  --url http://localhost:8080/user/password \
  --header "Authorization: Bearer $TOKEN" \
  --header 'Content-Type: application/json' \
  --data '{ "oldpassword": "password" ,"newpassword":"password123"}'
  
# Delete User
curl --request DELETE \
    --url http://localhost:8080/user/ \
    --header "Authorization: Bearer $TOKEN" \
    --header 'Content-Type: application/json'
    
# Get All Users
curl --request GET \
      --url http://localhost:8080/media/
      
# Create Movie
curl --request POST \
  --url http://localhost:8080/media/movie \
  --header "Authorization: Bearer $TOKEN" \
  --header 'Content-Type: application/json' \
  --data '{
  "title": "Inception",
  "description": "Paul Atreides unites with the Fremen.",
  "releaseYear": 2024,
  "genre": "SCIFI",
  "runtime": 166
}'
      
# Create Game
curl --request POST \
  --url http://localhost:8080/media/game \
  --header "Authorization: Bearer $TOKEN" \
  --header 'Content-Type: application/json' \
  --data '{
  "title": "Hollow Knight",
  "description": "Metroidvania in a ruined insect kingdom.",
  "releaseYear": 2017,
  "genre": "FANTASY",
  "platform": "NINTENDO"
}'
      
      
# Create Tv Show
curl --request POST \
  --url http://localhost:8080/media/tvshow \
  --header "Authorization: Bearer $TOKEN" \
  --header 'Content-Type: application/json' \
  --data '{
  "title": "Severance",
  "description": "Office workers split their work and private memories.",
  "releaseYear": 2022,
  "genre": "SCIFI",
  "episodeCount": 19
}'      

# Get By Title
curl --request GET \
  --url http://localhost:8080/media/name/Inception
  
#Get Media Created By User
curl --request GET \
  --url http://localhost:8080/media/user/22222222-2222-2222-2222-222222222222
  
#GetById
curl --request GET \
  --url http://localhost:8080/media/aaaaaaaa-0000-0000-0000-000000000002
  

  
#Update Movie
curl --request PUT \
  --url http://localhost:8080/media/movie/aaaaaaaa-0000-0000-0000-000000000002 \
  --header "Authorization: Bearer $TOKEN" \
  --header 'Content-Type: application/json' \
  --data '{
  "title": "Dune: Part Two",
  "description": "Paul Atreides unites with the Fremen. Directors Cut",
  "releaseYear": 2024,
  "genre": "SCIFI",
  "runtime": 166
}'
  
  
#Delete Movie
curl --request DELETE \
  --url http://localhost:8080/media/22222222-2222-2222-2222-222222222222 \
  --header "Authorization: Bearer $TOKEN"
  
