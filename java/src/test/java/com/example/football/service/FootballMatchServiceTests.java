package com.example.football.service;

import java.time.Clock;
import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneOffset;

import org.junit.jupiter.api.Test;

import static org.assertj.core.api.Assertions.assertThat;

class FootballMatchServiceTests {

    @Test
    void returnsSeventeenMatchesWithValidPropertiesAndPastDates() {
        Clock clock = Clock.fixed(Instant.parse("2026-11-30T14:00:00Z"), ZoneOffset.UTC);
        var matches = new FootballMatchService(clock).getMatches();
        LocalDateTime now = LocalDateTime.now(clock);

        assertThat(matches).hasSize(17).allSatisfy(match -> {
            assertThat(match.homeTeam()).isNotBlank();
            assertThat(match.awayTeam()).isNotBlank();
            assertThat(match.competition()).isNotBlank();
            assertThat(match.homeScore()).isGreaterThanOrEqualTo(0);
            assertThat(match.awayScore()).isGreaterThanOrEqualTo(0);
            assertThat(match.matchDate()).isNotNull().isBeforeOrEqualTo(now);
        });
    }
}
