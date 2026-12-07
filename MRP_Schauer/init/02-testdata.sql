-- =====================================================================
-- Test data - runs after 01-schema.sql (alphabetical order)
-- Fixed UUIDs so they can be used directly in Insomnia / curl / tests.
-- Login for all users: password123
-- =====================================================================

-- Users
INSERT INTO users (user_id, username, password_hash) VALUES
                                                         ('11111111-1111-1111-1111-111111111111', 'alice',   '600000.yRb4zl3+D3lhKLjJqBTMgA==.H2uLauZpCcIH4ZKkPBkOnRcUTFmSH49mxpN0c2Z9KzE='),
                                                         ('22222222-2222-2222-2222-222222222222', 'bob',     '600000.HveH0cTCVt5hsazgkk7C7g==.SpknCcMMquWDcr9hZ5U/ybyl+99Sbo7ES7/4tAsygfk='),   
                                                         ('33333333-3333-3333-3333-333333333333', 'charlie', '600000.PgclueLn5mjWRBa9cBZB8Q==.SyxIw1nonW6frmmxHN8jJAEt8nQVbhgsuZsDUjETgtk='),
                                                         ('44444444-4444-4444-4444-444444444444', 'tester',  '600000.pdvXEQrUfalIG85+Qc8QEA==.DsuIrqKmuP3FLTSYv18P8Clrg62y5jNFfzxI8vLVx3I=');

-- Media (parent rows)
INSERT INTO media (media_id, title, description, release_year, genres, age_restriction, user_id) VALUES
                                                                                                     -- movies
                                                                                                     ('aaaaaaaa-0000-0000-0000-000000000001', 'Inception',       'A thief enters dreams to plant an idea.',    2010, '{SCIFI,ACTION,THRILLER}', 12, '11111111-1111-1111-1111-111111111111'),
                                                                                                     ('aaaaaaaa-0000-0000-0000-000000000002', 'The Conjuring',   'Paranormal investigators help a family.',    2013, '{HORROR,THRILLER}',       16, '11111111-1111-1111-1111-111111111111'),
                                                                                                     ('aaaaaaaa-0000-0000-0000-000000000003', 'La La Land',      'A musician and an actress fall in love.',    2016, '{ROMANCE,DRAMA,COMEDY}',   0, '22222222-2222-2222-2222-222222222222'),
                                                                                                     -- tv shows
                                                                                                     ('bbbbbbbb-0000-0000-0000-000000000001', 'The Expanse',     'Conflict between Earth, Mars and the Belt.', 2015, '{SCIFI,DRAMA}',           16, '22222222-2222-2222-2222-222222222222'),
                                                                                                     ('bbbbbbbb-0000-0000-0000-000000000002', 'The Witcher',     'A monster hunter in a fantasy world.',       2019, '{FANTASY,ACTION}',        16, '11111111-1111-1111-1111-111111111111'),
                                                                                                     -- games
                                                                                                     ('cccccccc-0000-0000-0000-000000000001', 'Elden Ring',      'Open-world action RPG.',                     2022, '{FANTASY,ACTION,ADVENTURE}', 16, '22222222-2222-2222-2222-222222222222'),
                                                                                                     ('cccccccc-0000-0000-0000-000000000002', 'Halo Infinite',   'Master Chief returns.',                      2021, '{SCIFI,ACTION}',          16, '11111111-1111-1111-1111-111111111111'),
                                                                                                     ('cccccccc-0000-0000-0000-000000000003', 'Resident Evil 4', 'Survival horror remake.',                    2023, '{HORROR,ACTION}',         18, '22222222-2222-2222-2222-222222222222');

-- Child rows (one per media, decides the subtype)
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

-- Ratings (one per user per media)
-- dddddddd-...-0007 is NOT confirmed yet -> bob (creator of Elden Ring) has to confirm it
INSERT INTO ratings (rating_id, media_id, user_id, score, comment, is_confirmed) VALUES
                                                                                     ('dddddddd-0000-0000-0000-000000000001', 'aaaaaaaa-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 5, 'Mind-bending, loved it.',         TRUE),
                                                                                     ('dddddddd-0000-0000-0000-000000000002', 'aaaaaaaa-0000-0000-0000-000000000001', '22222222-2222-2222-2222-222222222222', 4, 'Great, but confusing at times.',  TRUE),
                                                                                     ('dddddddd-0000-0000-0000-000000000003', 'aaaaaaaa-0000-0000-0000-000000000003', '11111111-1111-1111-1111-111111111111', 3, NULL,                              FALSE),
                                                                                     ('dddddddd-0000-0000-0000-000000000004', 'bbbbbbbb-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 5, 'Best sci-fi show.',               TRUE),
                                                                                     ('dddddddd-0000-0000-0000-000000000005', 'cccccccc-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 5, 'Hard but fair.',                  TRUE),
                                                                                     ('dddddddd-0000-0000-0000-000000000006', 'cccccccc-0000-0000-0000-000000000003', '22222222-2222-2222-2222-222222222222', 2, 'Too scary for me.',               TRUE),
                                                                                     ('dddddddd-0000-0000-0000-000000000007', 'cccccccc-0000-0000-0000-000000000001', '33333333-3333-3333-3333-333333333333', 4, 'Beautiful world, brutal bosses.', FALSE),
                                                                                     ('dddddddd-0000-0000-0000-000000000008', 'bbbbbbbb-0000-0000-0000-000000000002', '33333333-3333-3333-3333-333333333333', 4, 'Better than expected.',           TRUE),
                                                                                     ('dddddddd-0000-0000-0000-000000000009', 'aaaaaaaa-0000-0000-0000-000000000001', '33333333-3333-3333-3333-333333333333', 5, NULL,                              FALSE);

-- Likes on ratings (nobody likes their own rating)
INSERT INTO rating_likes (rating_id, user_id) VALUES
                                                  ('dddddddd-0000-0000-0000-000000000001', '22222222-2222-2222-2222-222222222222'),
                                                  ('dddddddd-0000-0000-0000-000000000001', '33333333-3333-3333-3333-333333333333'),
                                                  ('dddddddd-0000-0000-0000-000000000004', '33333333-3333-3333-3333-333333333333'),
                                                  ('dddddddd-0000-0000-0000-000000000006', '11111111-1111-1111-1111-111111111111');

-- Favorites
INSERT INTO favorites (user_id, media_id) VALUES
                                              ('11111111-1111-1111-1111-111111111111', 'aaaaaaaa-0000-0000-0000-000000000001'),
                                              ('11111111-1111-1111-1111-111111111111', 'cccccccc-0000-0000-0000-000000000001'),
                                              ('22222222-2222-2222-2222-222222222222', 'bbbbbbbb-0000-0000-0000-000000000001'),
                                              ('33333333-3333-3333-3333-333333333333', 'aaaaaaaa-0000-0000-0000-000000000001'),
                                              ('33333333-3333-3333-3333-333333333333', 'bbbbbbbb-0000-0000-0000-000000000002');

-- ---------------------------------------------------------------------
-- Tokens that never expire (only for testing with the Postman collection)
-- Header: Authorization: Bearer mrp-tester-token
-- ---------------------------------------------------------------------
INSERT INTO tokens (token, user_id, expires_at) VALUES
                                                    ('mrp-tester-token',  '44444444-4444-4444-4444-444444444444', '2099-12-31 23:59:59'),
                                                    ('mrp-alice-token',   '11111111-1111-1111-1111-111111111111', '2099-12-31 23:59:59'),
                                                    ('mrp-bob-token',     '22222222-2222-2222-2222-222222222222', '2099-12-31 23:59:59'),
                                                    ('mrp-charlie-token', '33333333-3333-3333-3333-333333333333', '2099-12-31 23:59:59');