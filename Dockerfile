# Root Dockerfile - orchestrates frontend/backend in multi-service setup via docker-compose
# Individual service Dockerfiles live in each project folder.
FROM scratch
LABEL description="Root placeholder. Use docker-compose to run services."
