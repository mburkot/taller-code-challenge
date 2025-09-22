# Taller Code Challenge

## How to run

For you to run this project, you need .Net 8 and a Visual Studio installed, since we are using the EntityFrameworkCore.InMemory package there is no need to have a running SQL Server Instace.

Open the project with your Visual Studio and hit play:
![alt text](image.png)

This should open an swagger page:
![alt text](image-1.png)

## Testing endpoints

### Swagger

You can use the swagger to test both endpoints.
For the get one, you can send the request with a status or not.

For the post one, you will need all 3 properties to be in the request's body:

```
{
  "title": "Report Title",
  "content": "Report content",
  "status": "Active"
}
```

### Curl

You can also make curl calls

To Get endpoint:
```
curl -X 'GET' \
  'https://localhost:7053/Report' \
  -H 'accept: text/plain'
```

To Post endpoint:
```
curl -X 'POST' \
  'https://localhost:7053/Report' \
  -H 'accept: text/plain' \
  -H 'Content-Type: application/json' \
  -d '{
  "title": "string",
  "content": "string",
  "status": "string"
}'
```