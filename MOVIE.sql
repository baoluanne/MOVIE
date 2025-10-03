DROP TABLE IF EXISTS Account;
DROP TABLE IF EXISTS Actor;
DROP TABLE IF EXISTS ActorMovie;
DROP TABLE IF EXISTS Category;
DROP TABLE IF EXISTS CategoryMovie;
DROP TABLE IF EXISTS Comment;
DROP TABLE IF EXISTS Country;
DROP TABLE IF EXISTS CountryMovie;
DROP TABLE IF EXISTS Movie;
DROP TABLE IF EXISTS Director;
DROP TABLE IF EXISTS DirectorMovie;
Create table Account(
Username nvarchar(255) primary key,
Password nvarchar(255),
AccountName nvarchar(255),
Email nvarchar(255),
Phone nvarchar(255),
Address nvarchar(255),
Role nvarchar(255),
Avartar nvarchar(255)
);
Create table Movie(
Idmovie nvarchar(255) primary key,
NameMovie nvarchar(255),
PicMovie nvarchar(255),
watch int,
Evalute float,
InfoMovie nvarchar(255),
API nvarchar(255),
DateUpload datetime 
);
Create table Actor(
Idactor nvarchar(255) primary key,
InfoActor nvarchar(255),
NameActor nvarchar(255),
PicActor nvarchar(255)
);
Create table Director(
Iddirec nvarchar(255) primary key,
InfoDirec nvarchar(255),
NameDirec nvarchar(255),
PicDirec nvarchar(255)
);
Create table Category(
Idcategory nvarchar(255) primary key,
NameCategory nvarchar(255),
PicCategory nvarchar(255)
);
Create table Country(
Idcountry nvarchar(255) primary key,
NameCountry nvarchar(255),
);

Create table Comment(
IdComment nvarchar(255) primary key,
Username nvarchar(255),
Idmovie nvarchar(255),
DateComment datetime,
Comment nvarchar(255),
foreign key (Username) references Account(Username),
foreign key (Idmovie) references Movie(Idmovie)
);
create table ActorMovie(
Idactor nvarchar(255),
Idmovie nvarchar(255),
Primary key (Idmovie, Idactor),
foreign key (Idactor) references Actor(Idactor),
foreign key (Idmovie) references Movie(Idmovie)
);
create table DirectorMovie(
Iddirec nvarchar(255),
Idmovie nvarchar(255),
Primary key (Idmovie, Iddirec),
foreign key (Iddirec) references Director(Iddirec),
foreign key (Idmovie) references Movie(Idmovie)
);
create table CategoryMovie(
Idcategory nvarchar(255),
Idmovie nvarchar(255),
Primary key (Idmovie, Idcategory),
foreign key (Idcategory) references Category(Idcategory),
foreign key (Idmovie) references Movie(Idmovie)
);
create table CountryMovie(
Idcountry nvarchar(255),
Idmovie nvarchar(255),
Primary key (Idmovie, Idcountry),
foreign key (Idcountry) references Country(Idcountry),
foreign key (Idmovie) references Movie(Idmovie)
);
insert  into Account(Username, Password, AccountName, Email, Phone, Address, Role, Avartar)
values
('user1','123','duong bao luan','user1@gmail.com','0123456789','can tho','User','user1.jpg'),
('baoluannef','123','baoluannef','duongbaoluan23@gmail.com','0353930758','can tho','Admin','baoluannef.jpg');

insert into Movie (Idmovie, NameMovie, PicMovie, InfoMovie,DateUpload, watch, Evalute, API)
values
('movie1', N'Iron Man', '/assets/images/movie/Iron.jpg', N'When Tony Stark, an industrialist, is captured, he constructs a high-tech armoured suit to escape.Once he manages to escape, he decides to use his suit to fight against evil forces to save the world.','2020-03-03',10, 9.0, '/assets/video/video.mp4'),
('movie3', N'Amazing Spider-Man', '/assets/images/movie/spider.jpg', N'Peter Parker, an outcast high school student, gets bitten by a radioactive spider and attains superpowers. While unraveling his parents disappearance, he must fight against the Lizard.','2023-03-05', 15, 8.5, '/assets/video/video.mp4'),
('movie2', N'Captain American', '/assets/images/movie/captain.jpg', N'During World War II, Steve Rogers decides to volunteer in an experiment that transforms his weak body. He must now battle a secret Nazi organisation headed by Johann Schmidt to defend his nation.','2023-03-04',20, 9.5, '/assets/video/video.mp4'),
('movie4', N'Avengers: Endgame', '/assets/images/movie/endgame.jpg', N'After Thanos, an intergalactic warlord, disintegrates half of the universe,the Avengers must reunite and assemble again to reinvigorate their trounced allies and restore balance.','2023-03-06', 12, 8, '/assets/video/video.mp4'),


('movie5', N'Bố Già', '/assets/images/movie/bogia.jpg', N'Ba Sang makes daily sacrifices to support his dysfunctional family, which includes his siblings and his YouTuber son.','2020-03-07',25, 9.0, '/assets/video/video.mp4'),
('movie6', N'Con Nhót Mót Chồng', '/assets/images/movie/nhot.jpg', N'Bộ phim là câu chuyện của Nhót - người phụ nữ “chưa kịp già” đã sắp bị mãn kinh, vội vàng đi tìm chồng. Nhưng sâu thẳm trong cô, là khao khát muốn có.','2023-03-08', 17, 8.5, '/assets/video/video.mp4'),
('movie7', N'Mắt Biếc', '/assets/images/movie/macbiec.jpg', N'Through heartbreak and betrayal, a young man unrequited love for his childhood best friend endures for a generation in this sweeping romance.','2023-03-09',20, 9.5, '/assets/video/video.mp4'),

('movie8', N'Exhuma', '/assets/images/movie/exhuma.jpg', 'Exhuma is a 2024 South Korean supernatural horror film written and directed by Jang Jae-hyun and starring Choi Min-sik, Kim Go-eun, Yoo Hae-jin and Lee Do-hyun.','2024-03-06', 26, 8, '/assets/video/video.mp4'),
('movie9', N'IT', '/assets/images/movie/it.jpg', 'Seven helpless and bullied children are forced to face their worst nightmares when Pennywise, a shape-shifting clown, reappears. The clown, an ancient evil torments children before feeding on them.','2023-03-10',30, 9.0, '/assets/video/video.mp4'),

('movie10', N'Kung Fu Hustle', '/assets/images/movie/kungfu.jpg', N'An aspiring gangster pretends to be part of a notorious gang and tries to terrorise a neighbourhood. However, unknown to him, three martial arts experts live there and are ready to take him down.','2023-03-05', 15, 8.5, '/assets/video/video.mp4'),
('movie11', N'King of Comedy', '/assets/images/movie/vuahaikich.jpg', N'After flopping as a film extra, a know-it-all amateur (Stephen Chow) gives acting lessons to a barmaid (Cecilia Cheung).','2023-03-030',200, 9.5, '/assets/video/video.mp4'),

('movie12', N'One Piece Film: Red', '/assets/images/movie/red.jpg', N'Uta is a beloved singer, renowned for concealing her own identity when performing. Her voice is described as "otherworldly." Now, for the first time ever, Uta will reveal herself to the world at a live concert.','2023-03-024', 12, 8, '/assets/video/video.mp4'),
('movie13', N'Shin: Mononoke Ninja', '/assets/images/movie/shin.jpg', N'Crayon Shin-chan: Mononoke Ninja Chinpūden is a 2022 Japanese animated film produced by Shin-Ei Animation. It is the 30th film of the anime series Crayon Shin-chan. ','2020-03-027',250, 9.0, '/assets/video/video.mp4');


insert into Actor(Idactor, NameActor, PicActor, InfoActor)
values
('actor1',N'Andrew Garfield','/assets/images/actor/andrew.jpg',N'Andrew Russell Garfield is an English and American actor. He has received various accolades, including a Tony Award, a BAFTA TV Award and a Golden Globe, in addition to nominations for a Primetime Emmy Award.'),
('actor2',N'Robert Downey Jr','/assets/images/actor/robert.jpg',N'Robert John Downey Jr. is an American actor. His films as a leading actor have grossed over $14 billion worldwide, making him one of the highest-grossing actors of all time.'),
('actor3',N'Bill Skarsgård','/assets/images/actor/bill.jpg',N'Bill Istvan Günther Skarsgård is a Swedish actor. He is best known for portraying Pennywise in the horror films It and It Chapter Two, based on Stephen King novel of the same name.'),
('actor4',N'Thành Cry','/assets/images/actor/cry.jpg',N'Trấn Thành, full name Huỳnh Trấn Thành, is a Vietnamese comedian, actor, and a major presenter in Vietnamese television.'),
('actor5',N'Chris Evans','/assets/images/actor/evans.jpg',N'Christopher Robert Evans is an American actor. He began his career with roles in television series such as Opposite Sex in 2000.'),
('actor6',N'Lee Do-Hyun','/assets/images/actor/hyun.jpg',N'Lim Dong-hyun, known professionally as Lee Do-hyun, is a South Korean actor. He is best known for his roles in the film Exhuma and the television series Hotel del Luna, 18 Again, Sweet Home, Youth of May, The Glory, and The Good Bad Mother.'),
('actor7',N'Tiến Luật','/assets/images/actor/luat.jpg',N'Born: October 10, 1982 (age 41 years), Ho Chi Minh City'),
('actor8',N'Trần Nghĩa','/assets/images/actor/nghia.jpg',N'Born: January 13, 1993 (age 31 years), Hanoi'),
('actor9',N'Stephen Chow','/assets/images/actor/tinh.jpg',N'Stephen Chow Sing-chi is a Hong Kong filmmaker, former actor and comedian, known for Shaolin Soccer and Kung Fu Hustle.');

insert into Director(Iddirec, NameDirec, PicDirec, InfoDirec)
values
('direc1',N'Victor Vũ','/assets/images/direc/vu.jpg',N'Victor Vu is a Vietnamese-American film director, writer and producer. Along with critical acclaims, news media and public opinion have also accused Vu of plagiarism'),
('direc2',N'Thành Cry','/assets/images/direc/cry.jpg',N'Trấn Thành, full name Huỳnh Trấn Thành, is a Vietnamese comedian, actor, and a major presenter in Vietnamese television.'),
('direc3',N'Stephen Chow','/assets/images/direc/tinh.jpg',N'Stephen Chow Sing-chi is a Hong Kong filmmaker, former actor and comedian, known for Shaolin Soccer and Kung Fu Hustle.');

insert into Category(Idcategory, NameCategory, PicCategory)
values 
('cate1',N'Action Movie','/assets/images/logo/action.jpg'),
('cate2',N'Romantic Movie','/assets/images/logo/love.jpg'),
('cate3',N'Horrified Movie','/assets/images/logo/horror.png'),
('cate4',N'Humorous Movie','/assets/images/logo/comedy.jpg'),
('cate5',N'Cartoon Movie','/assets/images/logo/cartoon.jpg');

insert into Country(Idcountry, NameCountry)
values 
('vie',N'VietNam'),
('ame',N'America'),
('kor',N'Korea'),
('jap',N'Japan'),
('chi',N'China');

insert into CategoryMovie(Idcategory, Idmovie)
values
('cate1', 'movie1'),
('cate1', 'movie2'),
('cate1', 'movie4'),
('cate1', 'movie3'),

('cate2', 'movie5'),
('cate2', 'movie6'),
('cate2', 'movie7'),

('cate3', 'movie8'),
('cate3', 'movie9'),

('cate4', 'movie10'),
('cate4', 'movie11'),
('cate4', 'movie5'),
('cate4', 'movie6'),

('cate5', 'movie12'),
('cate5', 'movie13');

insert into CountryMovie(Idcountry, Idmovie)
values
('ame', 'movie1'),
('ame', 'movie2'),
('ame', 'movie3'),
('ame', 'movie4'),
('vie', 'movie5'),
('vie', 'movie6'),
('vie', 'movie7'),
('kor', 'movie8'),
('jap','movie12'),
('jap','movie13'),
('chi','movie10'),
('chi','movie11'),
('ame','movie9');

insert into ActorMovie(Idactor, Idmovie)
values 
('actor1','movie3'),
('actor2','movie1'),
('actor3','movie9'),
('actor4','movie5'),
('actor5','movie2'),
('actor6','movie8'),
('actor7','movie6'),
('actor8','movie7'),
('actor9','movie10'),
('actor9','movie11'),
('actor2','movie4'),
('actor1','movie4'),
('actor5','movie4');

insert into DirectorMovie(Iddirec, Idmovie)
values
('direc1','movie7'),
('direc2','movie5'),
('direc3','movie10'),
('direc3','movie11');


SELECT * FROM Account;
SELECT * FROM Actor;
SELECT * FROM ActorMovie;
SELECT * FROM Category;
SELECT * FROM CategoryMovie;
SELECT * FROM Comment;
SELECT * FROM Country;
SELECT * FROM CountryMovie;
SELECT * FROM Director;	
SELECT * FROM DirectorMovie;
SELECT * FROM Movie
