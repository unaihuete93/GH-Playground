package com.example.football.controller;

import com.example.football.service.FootballMatchService;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;

@Controller
public class FootballController {

    private final FootballMatchService matchService;

    public FootballController(FootballMatchService matchService) {
        this.matchService = matchService;
    }

    @GetMapping("/")
    public String index(Model model) {
        model.addAttribute("matches", matchService.getMatches());
        return "index";
    }

    @GetMapping("/Privacy")
    public String privacy() {
        return "privacy";
    }
}
