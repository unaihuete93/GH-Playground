package com.example.football.model;

import java.time.LocalDateTime;

public record FootballMatch(
        String homeTeam,
        String awayTeam,
        int homeScore,
        int awayScore,
        LocalDateTime matchDate,
        String competition) {
}
