print("Creating main users");

db = db.getSiblingDB("admin"); //Gets the Admin database

db.createUser({ user: "ADMIN", pwd: "ADMIN", roles:[{role:"root", db:"admin"}]}); //An admin user for the final user take admnistrive actions on the database, proceed with caution.
db.createUser({ user: "SERVER", pwd: "SERVER", roles:[{role:"readWriteAnyDatabase", db:"admin"}]}); //User to be used by the server to connect and make operations.

print("All basic users created, creating Databases and Collections");

print("Setting up the INDEX Database")
index = db.getSiblingDB("Index"); //Index, the index database stores everything that we search using PURR Next
index.createCollection("Cards"); //The cards collection where all cards data ins put into
index.createCollection("Sets"); //The Sets collection stores all sets
index.createCollection("Rulings"); //The Rulings collections stores all rulings
index.createCollection("News"); //News, holds all the published news about the server.
print("Done!");

print("Setting up the DATA Database")
data = db.getSiblingDB("Data"); //Data, the data database stores everything technical related, such as logs, queue and other things to come.
data.createCollection("Logs"); //Logs, when a search is done, the result of the operation is written to this collection/table
data.createCollection("Users"); //Users, made to lock some content behind a login-wall instead of showing everything to the public.
print("Done!")

print("Setup process finished, exiting current script execution!");