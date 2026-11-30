package com.example.football.service;

import java.time.Clock;
import java.time.LocalDateTime;
import java.util.List;

import com.example.football.model.FootballMatch;
import org.springframework.stereotype.Service;

@Service
public class FootballMatchService {

    private final Clock clock;

    public FootballMatchService(Clock clock) {
        this.clock = clock;
    }

    public List<FootballMatch> getMatches() {
        LocalDateTime now = LocalDateTime.now(clock);
        return List.of(
                new FootballMatch("Manchester United", "Liverpool", 2, 1, now.minusDays(1), "Premier League"),
                new FootballMatch("Barcelona", "Real Madrid", 3, 3, now.minusDays(2), "La Liga"),
                new FootballMatch("Bayern Munich", "Borussia Dortmund", 4, 2, now.minusDays(3), "Bundesliga"),
                new FootballMatch("Paris Saint-Germain", "Marseille", 1, 0, now.minusDays(1), "Ligue 1"),
                new FootballMatch("Juventus", "AC Milan", 2, 2, now.minusDays(4), "Serie A"),
                new FootballMatch("Chelsea", "Arsenal", 0, 3, now.minusHours(6), "Premier League"),
                new FootballMatch("Inter Milan", "Napoli", 1, 1, now.minusDays(5), "Serie A"),
                new FootballMatch("Atletico Madrid", "Sevilla", 2, 0, now.minusDays(3), "La Liga"),
                new FootballMatch("Tottenham Hotspur", "Manchester City", 1, 4, now.minusHours(12), "Premier League"),
                new FootballMatch("RB Leipzig", "Bayer Leverkusen", 3, 2, now.minusDays(2), "Bundesliga"),
                new FootballMatch("Lyon", "Monaco", 2, 1, now.minusDays(6), "Ligue 1"),
                new FootballMatch("Porto", "Benfica", 0, 2, now.minusDays(1), "Primeira Liga"),
                new FootballMatch("Argentina", "France", 3, 3, now.minusDays(7), "FIFA World Cup"),
                new FootballMatch("Morocco", "Portugal", 1, 0, now.minusDays(8), "FIFA World Cup"),
                new FootballMatch("Brazil", "Croatia", 1, 1, now.minusDays(9), "FIFA World Cup"),
                new FootballMatch("England", "Senegal", 3, 0, now.minusDays(10), "FIFA World Cup"),
                new FootballMatch("Netherlands", "United States", 3, 1, now.minusDays(11), "FIFA World Cup"));
    }
}
