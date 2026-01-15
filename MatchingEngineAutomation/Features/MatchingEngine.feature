Feature: Matching Engine Products Verification

Scenario: Verify Supported Products in Repertoire Management Module
	Given I navigate to the Matching Engine website
	When I expand the Modules menu
	And I click on Repertoire Management Module
	And I scroll to the 'Additional Features' section
	And I click on 'Products Supported'
	Then I should see the list of supported products
