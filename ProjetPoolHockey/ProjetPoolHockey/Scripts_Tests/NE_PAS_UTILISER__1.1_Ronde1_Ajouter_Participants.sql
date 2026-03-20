
	USE ProjetPoolHockeyContext
	GO

	INSERT INTO AspNetUsers (Pseudo, Nom, Prenom, Cellulaire, Courriel, MotPasse, EstAvise, GroupeId, AccessFailedCount)
	VALUES ('Dominic','Dominic','Dominic','123-456-7890','dominic@courriel.com','123456',1,1,0),
			('Éric','Éric','Éric','123-456-7890','eric@courriel.com','123456',1,1,0),
			('Jim','Jim','Jim','123-456-7890','jim@courriel.com','123456',1,1,0),
			('Christian','Christian','Christian','123-456-7890','christian@courriel.com','123456',1,1,0)
	GO