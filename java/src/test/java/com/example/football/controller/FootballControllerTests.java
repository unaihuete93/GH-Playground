package com.example.football.controller;

import java.time.LocalDateTime;
import java.util.List;

import com.example.football.model.FootballMatch;
import com.example.football.service.FootballMatchService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.bean.override.mockito.MockitoBean;
import org.springframework.test.web.servlet.MockMvc;

import static org.hamcrest.Matchers.containsString;
import static org.hamcrest.Matchers.matchesPattern;
import static org.mockito.BDDMockito.given;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.content;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.xpath;

@SpringBootTest
@AutoConfigureMockMvc
class FootballControllerTests {

    @Autowired
    private MockMvc mvc;

    @MockitoBean
    private FootballMatchService matchService;

    @Test
    void rendersMatchesWithWinnerLoserAndDrawColors() throws Exception {
        var date = LocalDateTime.of(2026, 1, 1, 12, 0);
        given(matchService.getMatches()).willReturn(List.of(
                new FootballMatch("Home", "Away", 2, 1, date, "Competition"),
                new FootballMatch("Home", "Away", 0, 3, date, "Competition"),
                new FootballMatch("Home", "Away", 1, 1, date, "Competition")));

        mvc.perform(get("/"))
                .andExpect(status().isOk())
                .andExpect(xpath("//article").nodeCount(3))
                .andExpect(xpath("//article[1]//h2[@class='home-team']").string("Home"))
                .andExpect(xpath("//article[1]//h2[@class='away-team']").string("Away"))
                .andExpect(xpath("//article[1]//strong").string("Competition"))
                .andExpect(xpath("//article[1]//span[contains(@class,'bg-success')]").string("2"))
                .andExpect(xpath("//article[1]//span[contains(@class,'bg-danger')]").string("1"))
                .andExpect(xpath("//article[2]//span[contains(@class,'bg-danger')]").string("0"))
                .andExpect(xpath("//article[2]//span[contains(@class,'bg-success')]").string("3"))
                .andExpect(xpath("//article[3]//span[contains(@class,'bg-secondary')]").nodeCount(2))
                .andExpect(xpath("//article[3]//span[contains(@class,'bg-warning')]").string("Draw"))
                .andExpect(xpath("//article[position() < 3]//span[contains(@class,'bg-warning')]").nodeCount(0))
                .andExpect(xpath("//article[1]//time").string(matchesPattern("[A-Z][a-z]{2} \\d{2}, \\d{4} \\d{2}:\\d{2}")))
                .andExpect(xpath("//meta[@name='viewport']/@content").string("width=device-width, initial-scale=1.0"))
                .andExpect(xpath("//link[@rel='stylesheet']/@href").string("/css/site.css"))
                .andExpect(xpath("//nav//a[@href='/Privacy']").string("Privacy"));
    }

    @Test
    void rendersThePrivacyPageWithSharedNavigation() throws Exception {
        mvc.perform(get("/Privacy"))
                .andExpect(status().isOk())
                .andExpect(xpath("//title").string("Privacy Policy - FootballResultsWeb"))
                .andExpect(xpath("//main/h1").string("Privacy Policy"))
                .andExpect(xpath("//main/p").string("Use this page to detail your site's privacy policy."))
                .andExpect(xpath("//nav//a[@href='/'][text()='Home']").exists())
                .andExpect(xpath("//footer//a[@href='/Privacy']").exists());
    }

    @Test
    void servesTheLocalStylesheet() throws Exception {
        mvc.perform(get("/css/site.css"))
                .andExpect(status().isOk())
                .andExpect(content().contentTypeCompatibleWith("text/css"))
                .andExpect(content().string(containsString(".match-grid")));
    }

    @Test
    void doesNotExposeTheDotnetDemoController() throws Exception {
        mvc.perform(get("/demo/read-file").param("path", "not-a-real-file"))
                .andExpect(status().isNotFound());
    }
}
