-- Init schema (PostgreSQL)

DROP TABLE IF EXISTS rating_likes CASCADE;
DROP TABLE IF EXISTS favorites    CASCADE;
DROP TABLE IF EXISTS tokens       CASCADE;
DROP TABLE IF EXISTS ratings      CASCADE;
DROP TABLE IF EXISTS games        CASCADE;
DROP TABLE IF EXISTS tv_shows     CASCADE;
DROP TABLE IF EXISTS movies       CASCADE;
DROP TABLE IF EXISTS media        CASCADE;
DROP TABLE IF EXISTS users        CASCADE;
DROP TYPE  IF EXISTS genre;
DROP TYPE  IF EXISTS platform;

-- Enums
CREATE TYPE genre    AS ENUM ('ACTION', 'ADVENTURE', 'COMEDY', 'DRAMA', 'FANTASY', 'HORROR', 'ROMANCE', 'SCIFI', 'THRILLER');
CREATE TYPE platform AS ENUM ('PC', 'XBOX', 'PLAYSTATION', 'NINTENDO');

-- Users
CREATE TABLE users (
                       user_id       UUID         PRIMARY KEY DEFAULT gen_random_uuid(),
                       username      VARCHAR(50)  NOT NULL UNIQUE,
                       password_hash VARCHAR(255) NOT NULL
);

-- Media (base table)
CREATE TABLE media (
                       media_id        UUID         PRIMARY KEY DEFAULT gen_random_uuid(),
                       title           VARCHAR(255) NOT NULL,
                       description     TEXT,
                       release_year    INT          CHECK (release_year BETWEEN 1800 AND 2100),
                       genres          genre[]      NOT NULL CHECK (cardinality(genres) > 0),
                       age_restriction INT          NOT NULL DEFAULT 0 CHECK (age_restriction BETWEEN 0 AND 18),
                       user_id         UUID         NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
                       created_at      TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_media_user ON media(user_id);

-- Media subtypes (PK = FK to media)
CREATE TABLE movies (
                        media_id UUID PRIMARY KEY REFERENCES media(media_id) ON DELETE CASCADE,
                        runtime  INT  NOT NULL CHECK (runtime > 0)
);

CREATE TABLE tv_shows (
                          media_id      UUID PRIMARY KEY REFERENCES media(media_id) ON DELETE CASCADE,
                          episode_count INT  NOT NULL CHECK (episode_count >= 0)
);

CREATE TABLE games (
                       media_id UUID     PRIMARY KEY REFERENCES media(media_id) ON DELETE CASCADE,
                       platform platform NOT NULL
);

-- Ratings (one per user per media, comment visible after confirmation by media creator)
CREATE TABLE ratings (
                         rating_id    UUID      PRIMARY KEY DEFAULT gen_random_uuid(),
                         media_id     UUID      NOT NULL REFERENCES media(media_id) ON DELETE CASCADE,
                         user_id      UUID      NOT NULL REFERENCES users(user_id)  ON DELETE CASCADE,
                         score        INT       NOT NULL CHECK (score BETWEEN 1 AND 5),
                         comment      TEXT,
                         is_confirmed BOOLEAN   NOT NULL DEFAULT FALSE,
                         created_at   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                         CONSTRAINT uq_rating_user_media UNIQUE (user_id, media_id)
);

CREATE INDEX idx_ratings_media ON ratings(media_id);

-- Likes on ratings (one like per user per rating)
CREATE TABLE rating_likes (
                              rating_id  UUID      NOT NULL REFERENCES ratings(rating_id) ON DELETE CASCADE,
                              user_id    UUID      NOT NULL REFERENCES users(user_id)     ON DELETE CASCADE,
                              created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                              PRIMARY KEY (rating_id, user_id)
);

-- Favorites (user marks media)
CREATE TABLE favorites (
                           user_id    UUID      NOT NULL REFERENCES users(user_id)  ON DELETE CASCADE,
                           media_id   UUID      NOT NULL REFERENCES media(media_id) ON DELETE CASCADE,
                           created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                           PRIMARY KEY (user_id, media_id)
);

CREATE INDEX idx_favorites_media ON favorites(media_id);

-- Tokens
CREATE TABLE tokens (
                        token      VARCHAR(255) PRIMARY KEY,
                        user_id    UUID         NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
                        created_at TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        expires_at TIMESTAMP    NOT NULL
);

CREATE INDEX idx_tokens_user ON tokens(user_id);