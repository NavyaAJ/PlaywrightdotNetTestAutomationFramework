Feature: ICT Search and Filter

    As a User of WTW ICT website, https://www.wtwco.com/ICT
    I want to search for specifc terms like IFRS17 and  filter the results
    So that I can access relevant links for my selected region

    @ictSearch
    Scenario Outline: Search for content, filter and validate the links
        Given I navigate to the WTW ICT homepage
        When I change the location and language from the top-left corenr to <location> and <language> under the region <region>
        Then the selected location and language is updated corresponding to <locale>
        When I search for <searchTerm>
        Then I should be able to see results for <searchTerm>
        And the results should be sorted by <sortOption>
        When I filter the content type by <filterOption>
        Then each <filterOption> should display a link starting with WTW website base URL and <locale>

        Examples:
            | region                 | location      | language | searchTerm | locale | sortOption | filterOption  |
            | Americas               | United States | English  | IFRS 17    | en-us  | Date       | Article       |
            #| Asia-Pacific           | India         | English  | IFRS 17    | en-in  | Date       | Press Release |
            #| Middle East and Africa | Egypt         | English  | IFRS 17    | en-eg  | Relevancy  | Webcast       |