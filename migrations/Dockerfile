# Brings a database to the schema of this commit: psql and the SQL of every module folder here. It is built with this
# folder as its context, from the commit of the application image, and runs before that image: the application applies
# nothing and refuses to start while a migration is missing.
# A repository that does not enable a module names its folder in a .dockerignore beside this file.
FROM postgres:19-alpine
COPY . /migrations/
USER postgres
ENTRYPOINT ["sh", "/migrations/apply.sh"]
