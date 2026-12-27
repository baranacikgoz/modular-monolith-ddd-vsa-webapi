# The Keycloak of the tests with the realm already in its database. A first start prepares the server and imports the
# realm, which takes several times longer than every later one. Common.Tests/KeycloakTestImage.cs builds this image. The
# administrator is part of it as well, because Keycloak creates one at the first start only.
ARG KEYCLOAK_IMAGE
FROM ${KEYCLOAK_IMAGE}
# The tests ask for the health endpoints. A server that was prepared without them prepares itself again.
ENV KC_HEALTH_ENABLED=true
ARG ADMIN_USERNAME
ARG ADMIN_PASSWORD
COPY realm-modular-monolith.json /opt/keycloak/data/import/
RUN export KC_BOOTSTRAP_ADMIN_USERNAME="$ADMIN_USERNAME" KC_BOOTSTRAP_ADMIN_PASSWORD="$ADMIN_PASSWORD"; \
 /opt/keycloak/bin/kc.sh start-dev --import-realm > /tmp/first-start.log 2>&1 & \
 server=$!; \
 until grep -q "Listening on" /tmp/first-start.log 2>/dev/null; do \
   kill -0 "$server" 2>/dev/null || { cat /tmp/first-start.log; exit 1; }; \
   sleep 0.2; \
 done; \
 kill "$server"; wait "$server"; \
 grep -q "Realm 'modular-monolith' imported" /tmp/first-start.log || { cat /tmp/first-start.log; exit 1; }
