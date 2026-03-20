
	USE ProjetPoolHockeyContext
	GO

	--INSERT INTO Rondes (Numero, Statut, SaisonId)
	--VALUES (1, 1, 1)
	--GO

	UPDATE Rondes
	SET Statut = 1
	WHERE Numero = 1
	GO

	INSERT INTO Series (Statut, GagnantId, RondeId)
	VALUES (1, NULL, 1),
			(1, NULL, 1),
			(1, NULL, 1),
			(1, NULL, 1),
			(1, NULL, 1),
			(1, NULL, 1),
			(1, NULL, 1),
			(1, NULL, 1)
	GO

	INSERT INTO SerieEquipes (Equipe1Id, Equipe1_Score, Equipe2Id, Equipe2_Score, SerieId)
	VALUES (6,0,10,0,1),
			(11,0,12,0,2),
			(8,0,16,0,3),
			(3,0,4,0,4),
			(17,0,20,0,5),
			(23,0,24,0,6),
			(25,0,28,0,7),
			(27,0,29,0,8)
	GO