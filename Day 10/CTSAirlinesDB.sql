CREATE DATABASE CTSAirlinesDB

USE CTSAirlinesDB
 
CREATE TABLE Flight(
    FlightNo CHAR(6)  PRIMARY KEY,
    FromCity VARCHAR(20),
    ToCity VARCHAR(20),
    TotalSeats int
)
 
CREATE TABLE FlightSchedule(
    FlightNo CHAR(6),
    FlightDate DATE,
    DepartTime DATETIME,
    ArriveTime DATETIME,
    PRIMARY KEY(FlightNo,FlightDate),
    FOREIGN KEY(FlightNo) REFERENCES Flight(FlightNo)
)

CREATE TABLE Reservation(
    PNR CHAR(6)  PRIMARY KEY,
    FlightNo CHAR(6),
    FlightDate DATE,
    ReservationDate DATETIME,
    FOREIGN KEY (FlightNo,FlightDate) REFERENCES  FlightSchedule(FlightNo,FlightDate)
)

CREATE TABLE Passenger(
    PNR CHAR(6),
    PassengerNo int,
    PassengerName VARCHAR(20),
    Gender CHAR(1) CHECK (Gender IN ('M','F','O')),
    Age SMALLINT,
    PRIMARY KEY(PNR,PassengerNo),
    FOREIGN KEY(PNR) REFERENCES Reservation(PNR)
)
 