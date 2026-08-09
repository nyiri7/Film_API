INSERT INTO Genres (Name) 
VALUES
('Action'),
('Comedy'),
('Drama'),
('Sci-Fi'),
('Horror');

INSERT INTO Persons (FirstName, LastName, DateOfBirth) 
VALUES
('Tom', 'Hanks', '1956-07-09'),
('Meryl', 'Streep', '1949-06-22'),
('Leonardo', 'DiCaprio', '1974-11-11'),
('Scarlett', 'Johansson', '1984-11-22'),
('Denzel', 'Washington', '1954-12-28');

INSERT INTO Films (FilmLinkID, Title, Description, ReleaseDate, GenreId) 
VALUES
(1001, 'Inception', 'A thief who steals corporate secrets through dream-sharing technology.', '2010-07-16', 4),
(1002, 'Forrest Gump', 'The presidencies of Kennedy and Johnson, the Vietnam War, and more through the eyes of an Alabama man.', '1994-07-06', 3),
(1003, 'The Avengers', 'Earth''s mightiest heroes must come together and learn to fight as a team.', '2012-05-04', 1),
(1004, 'Superbad', 'Two co-dependent high school seniors are forced to deal with separation anxiety.', '2007-08-17', 2),
(1005, 'A Quiet Place', 'A family is forced to live in silence while hiding from creatures that hunt by sound.', '2018-04-06', 5);

INSERT INTO FilmCasts (FilmID, PersonID, CharacterName) 
VALUES
(1, 3, 'Cobb'),
(2, 1, 'Forrest Gump'),
(3, 4, 'Natasha Romanoff / Black Widow'),
(4, 2, 'Jane (Cameo)'),
(5, 5, 'Lee (Cameo)');