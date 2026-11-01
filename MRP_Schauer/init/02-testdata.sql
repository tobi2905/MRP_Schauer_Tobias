-- =====================================================================
-- Test data - runs after 01-schema.sql (alphabetical order)
-- Fixed UUIDs so they can be used directly in Postman / curl / tests.
-- =====================================================================

-- ---------------------------------------------------------------------
-- Users
-- Passwords are hashed with PasswordHasher (PBKDF2-SHA256, 600k iterations).
-- Login for both users:  password123
-- ---------------------------------------------------------------------
INSERT INTO users (user_id, username, password_hash) VALUES
                                                         ('11111111-1111-1111-1111-111111111111', 'alice', '600000.yRb4zl3+D3lhKLjJqBTMgA==.H2uLauZpCcIH4ZKkPBkOnRcUTFmSH49mxpN0c2Z9KzE='),
                                                         ('22222222-2222-2222-2222-222222222222', 'bob',   '600000.HveH0cTCVt5hsazgkk7C7g==.SpknCcMMquWDcr9hZ5U/ybyl+99Sbo7ES7/4tAsygfk=');

-- ---------------------------------------------------------------------
-- Media (parent rows)
-- ---------------------------------------------------------------------
INSERT INTO media (media_id, title, description, release_year, genre, user_id) VALUES
                                                                                   -- movies
                                                                                   ('aaaaaaaa-0000-0000-0000-000000000001', 'Inception',       'A thief enters dreams to plant an idea.',      2010, 'SCIFI',   '11111111-1111-1111-1111-111111111111'),
                                                                                   ('aaaaaaaa-0000-0000-0000-000000000002', 'The Conjuring',   'Paranormal investigators help a family.',      2013, 'HORROR',  '11111111-1111-1111-1111-111111111111'),
                                                                                   ('aaaaaaaa-0000-0000-0000-000000000003', 'La La Land',      'A musician and an actress fall in love.',      2016, 'ROMANCE', '22222222-2222-2222-2222-222222222222'),
                                                                                   -- tv shows
                                                                                   ('bbbbbbbb-0000-0000-0000-000000000001', 'The Expanse',     'Conflict between Earth, Mars and the Belt.',   2015, 'SCIFI',   '22222222-2222-2222-2222-222222222222'),
                                                                                   ('bbbbbbbb-0000-0000-0000-000000000002', 'The Witcher',     'A monster hunter in a fantasy world.',         2019, 'FANTASY', '11111111-1111-1111-1111-111111111111'),
                                                                                   -- games
                                                                                   ('cccccccc-0000-0000-0000-000000000001', 'Elden Ring',      'Open-world action RPG.',                       2022, 'FANTASY', '22222222-2222-2222-2222-222222222222'),
                                                                                   ('cccccccc-0000-0000-0000-000000000002', 'Halo Infinite',   'Master Chief returns.',                        2021, 'ACTION',  '11111111-1111-1111-1111-111111111111'),
                                                                                   ('cccccccc-0000-0000-0000-000000000003', 'Resident Evil 4', 'Survival horror remake.',                      2023, 'HORROR',  '22222222-2222-2222-2222-222222222222');

-- ---------------------------------------------------------------------
-- Child rows (one per media, decides the subtype)
-- ---------------------------------------------------------------------
INSERT INTO movies (media_id, runtime) VALUES
                                           ('aaaaaaaa-0000-0000-0000-000000000001', 148),
                                           ('aaaaaaaa-0000-0000-0000-000000000002', 112),
                                           ('aaaaaaaa-0000-0000-0000-000000000003', 128);

INSERT INTO tv_shows (media_id, episode_count) VALUES
                                                   ('bbbbbbbb-0000-0000-0000-000000000001', 62),
                                                   ('bbbbbbbb-0000-0000-0000-000000000002', 24);

INSERT INTO games (media_id, platform) VALUES
                                           ('cccccccc-0000-0000-0000-000000000001', 'PC'),
                                           ('cccccccc-0000-0000-0000-000000000002', 'XBOX'),
                                           ('cccccccc-0000-0000-0000-000000000003', 'PLAYSTATION');

-- ---------------------------------------------------------------------
-- Ratings (one per user per media)
-- ---------------------------------------------------------------------
INSERT INTO ratings (media_id, user_id, score, comment) VALUES
                                                            ('aaaaaaaa-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 5, 'Mind-bending, loved it.'),
                                                            ('aaaaaaaa-0000-0000-0000-000000000001', '22222222-2222-2222-2222-222222222222', 4, 'Great, but confusing at times.'),
                                                            ('aaaaaaaa-0000-0000-0000-000000000003', '11111111-1111-1111-1111-111111111111', 3, NULL),
                                                            ('bbbbbbbb-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 5, 'Best sci-fi show.'),
                                                            ('cccccccc-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 5, 'Hard but fair.'),
                                                            ('cccccccc-0000-0000-0000-000000000003', '22222222-2222-2222-2222-222222222222', 2, 'Too scary for me.');