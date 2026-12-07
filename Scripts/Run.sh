echo "- Starting Stack -"
(cd ../. && exec docker compose -f ./docker-compose-postgres.yaml up -d)
echo "- Script End -"