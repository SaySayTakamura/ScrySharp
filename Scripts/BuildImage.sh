echo "- BUILDING IMAGE -"
(cd ../. && exec docker build --no-cache -t scrysharp-dev -f Dockerfile .)
echo "- DONE -"