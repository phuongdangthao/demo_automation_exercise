# Automation Exercise Website Requirements

## Purpose

Define the sample project's testable functional requirements and baseline test constraints for the shopper-facing Automation Exercise storefront. The statements use a User Story style with Given/When/Then acceptance criteria as approved source input for the Testing Team; they are not Azure DevOps work items and do not instruct the AI Agent to create or modify User Stories.

## Scope

### In scope

- Storefront navigation, product browsing, categories, brands, search and product details.
- Account registration, login, logout and account deletion.
- Cart management and checkout, including order confirmation and invoice download.
- Product reviews, Contact Us form and newsletter subscription.
- Execution of every in-scope UI scenario on current stable desktop versions of Google Chrome and Microsoft Edge at a 1920 × 1080 viewport, with results recorded separately by browser.
- Synthetic test data only. Do not use real personal or payment information. Delete test accounts created during a run when the scenario permits.

### Out of scope

- The API practice interface and its API endpoints.
- The Test Cases listing page as a product feature; its published UI scenarios are used as a requirements source.
- Video tutorials.
- Mobile/tablet compatibility, accessibility testing and performance testing.

## Requirement sources and interpretation

- [Automation Exercise storefront](https://automationexercise.com/)
- [Published UI test cases](https://automationexercise.com/test_cases)

These requirements use the live storefront and its published UI scenarios as source material, then apply simple baseline rules for unspecified behavior so the sample project has testable expectations.

The requirement IDs in this document (REQ-001, REQ-002, etc.) are local reference IDs, not Azure DevOps work-item IDs. In a live project, the Testing Team and AI Agent consume User Stories and Acceptance Criteria created and maintained by the Product Owner or designated upstream owner. They do not create or change product requirements.

## Sample Requirements and Acceptance Criteria

### REQ-001 — Navigate the storefront

**As a** shopper, **I want** to navigate the storefront and return to the top of a long page, **so that** I can find content and move between sections.

- **Given** the home page is loaded, **when** I select an in-scope primary navigation item, **then** the corresponding Home, Products, Cart, Signup/Login or Contact Us destination opens.
- **Given** I am at the bottom of the home page, **when** I use the available scroll-to-top control, **then** the page returns to the top and the home-page introduction is visible.
- **Given** I am at the bottom of the home page, **when** I scroll upward without using the control, **then** the page returns to the top and the home-page introduction is visible.

### REQ-002 — Register an account

**As a** new shopper, **I want** to create an account using my profile and address details, **so that** I can sign in and complete account-based checkout.

- **Given** I am on Signup/Login and enter a name and an unused email address, **when** I submit signup, **then** I am shown the account-information form.
- **Given** I enter an email address during registration, **when** it does not follow a valid email format, **then** registration is blocked and a clear validation message is shown.
- **Given** I complete the account-information form with the supported profile, birth-date, address and contact fields, **when** I create the account, **then** an account-created confirmation is shown.
- **Given** I enter a password during registration, **when** it contains at least one letter, one number, one uppercase letter and one special character and all required fields contain valid values, **then** I can submit the form.
- **Given** a required registration field is missing or invalid, **when** I submit the form, **then** account creation is blocked and a clear validation message is shown.
- **Given** account creation succeeds, **when** I continue, **then** the site shows that I am logged in as the registered user.
- **Given** an email address is already registered, **when** I try to sign up with it, **then** the site shows an email-already-exists message and does not create a second account.

For the sample project, registration requires title, name, email, password, date of birth, first and last name, address, country, state, city, postal code and mobile number. Company, Address 2, newsletter and partner-offer checkboxes are optional.

### REQ-003 — Sign in and sign out

**As a** registered shopper, **I want** to sign in and sign out, **so that** I can access my account securely.

- **Given** I provide a registered email and matching password, **when** I submit the login form, **then** the site shows that I am logged in as my account name.
- **Given** I enter an email that does not follow a valid email format, **when** I submit the login form, **then** login is blocked and a clear validation message is shown.
- **Given** I provide an invalid email/password combination, **when** I submit the login form, **then** the site shows an invalid-credentials message and does not sign me in.
- **Given** I am signed in, **when** I select Logout, **then** I am signed out and returned to the login page.

### REQ-004 — Delete an account

**As a** signed-in shopper, **I want** to delete my account, **so that** I can remove an account created for the practice flow.

- **Given** I am signed in, **when** I select Delete Account, **then** the site shows an account-deleted confirmation.
- **Given** the deletion confirmation is shown, **when** I continue, **then** I return to the storefront.

### REQ-005 — Browse the product catalogue and details

**As a** shopper, **I want** to browse products and view their details, **so that** I can decide what to add to my cart.

- **Given** I open Products, **when** the page loads, **then** the product catalogue is visible.
- **Given** the catalogue is visible, **when** I open a product, **then** its name, category, price, availability, condition and brand are displayed.

### REQ-006 — Browse by category and brand

**As a** shopper, **I want** to filter products by category or brand, **so that** I can find relevant products.

- **Given** the category list is visible, **when** I select a category and a subcategory, **then** the matching category page and products are displayed.
- **Given** the brand list is visible, **when** I select a brand, **then** the brand page displays products for that brand.
- **Given** I am viewing one brand, **when** I select another brand, **then** the page changes to the selected brand and displays its products.

### REQ-007 — Search for products

**As a** shopper, **I want** to search for products by name or keyword, **so that** I can locate matching catalogue items.

- **Given** I enter a product keyword on Products, **when** I submit the search, **then** the searched-products section is shown with matching products.
- **Given** search results are shown, **when** I review the result list, **then** every returned product name contains the submitted keyword, without case sensitivity.
- **Given** no product name contains the submitted keyword, **when** I submit the search, **then** the page displays “No products found.”

### REQ-008 — Manage cart contents

**As a** shopper, **I want** to add products, set quantity and remove items, **so that** my cart reflects the items I intend to order.

- **Given** I add a product from the catalogue, **when** I open the cart, **then** that product appears in the cart.
- **Given** I add multiple products, **when** I open the cart, **then** each selected product, its price, quantity and line total are shown, along with the cart total.
- **Given** a product has a unit price and quantity, **when** cart totals are calculated, **then** its line total equals unit price multiplied by quantity and the subtotal equals the sum of line totals.
- **Given** no additional charges or discounts are displayed, **when** I view the cart total, **then** it equals the subtotal. If the site displays shipping, tax or a discount, **then** each amount is itemized and the final total equals subtotal plus displayed charges minus displayed discounts.
- **Given** prices are displayed in the catalogue or cart, **when** I view them, **then** they are displayed in Rs.
- **Given** I set a product quantity on its detail page before adding it, **when** I open the cart, **then** the selected quantity is shown for that product.
- **Given** a product is in my cart, **when** I remove that product, **then** it no longer appears in the cart.
- **Given** recommended items are displayed, **when** I add a recommended item and open the cart, **then** the selected item appears there.

### REQ-009 — Keep cart items available after login

**As a** shopper, **I want** items I added before login to remain in my cart after I sign in, **so that** I can continue shopping without rebuilding my cart.

- **Given** I add products to the cart while signed out, **when** I sign in and return to the cart, **then** those products remain visible in the cart.
- **Given** I have cart items and close the browser, **when** I start a new browser session, **then** the cart is empty; cart persistence across browser restarts is not required.

### REQ-010 — Complete checkout and place an order

**As a** shopper, **I want** to place an order from my cart, **so that** I can complete a purchase.

- **Given** I have products in my cart and am signed out, **when** I proceed to checkout and choose to register or sign in, **then** I can return to checkout with the cart contents available.
- **Given** I have registered before checkout or signed in before checkout, **when** I proceed to checkout, **then** the order review and address details are displayed.
- **Given** the order review is displayed, **when** I enter an order comment and proceed, **then** the payment form is displayed.
- **Given** I enter the fixed synthetic payment values defined below, **when** I submit payment, **then** the practice site displays an order-placed confirmation and no real payment is processed.

### REQ-011 — Verify checkout addresses

**As a** signed-in shopper, **I want** my account address details to appear during checkout, **so that** I can verify delivery and billing information before ordering.

- **Given** I registered an account with address details and have an item in my cart, **when** I open checkout, **then** the delivery address matches the address on my account.
- **Given** I registered an account with address details and have an item in my cart, **when** I open checkout, **then** the billing address matches the address on my account.

### REQ-012 — Download an order invoice

**As a** shopper who has placed an order, **I want** to download the invoice, **so that** I can retain an order record.

- **Given** an order has been placed successfully, **when** I select Download Invoice, **then** an invoice file is downloaded successfully.

### REQ-013 — Submit a product review

**As a** shopper, **I want** to submit a review on a product, **so that** I can share feedback about it.

- **Given** I open a product detail page, **when** I enter my name, email and review and submit it, **then** the site shows a review-submitted confirmation.

### REQ-014 — Contact the site

**As a** visitor, **I want** to submit a contact message, **so that** I can send feedback or an inquiry.

- **Given** I open Contact Us, **when** I provide my name, email, subject and message and submit the form, **then** the site requests confirmation before submission completes.
- **Given** I confirm the submission, **when** the form is accepted, **then** the site displays a successful-submission message.
- **Given** submission succeeds, **when** I select Home, **then** I return to the home page.
- **Given** I attach one `.txt`, `.pdf`, `.png` or `.jpg` file no larger than 5 MB, **when** I submit the contact form, **then** the attachment is accepted.
- **Given** I attach an unsupported file type or a file larger than 5 MB, **when** I submit the contact form, **then** submission is blocked and a clear file-validation message is shown.

### REQ-015 — Subscribe to the newsletter

**As a** visitor, **I want** to submit my email address for newsletter updates, **so that** I can subscribe from the home or cart page.

- **Given** I enter a valid email address in the home-page subscription form, **when** I submit it, **then** the site shows a successful-subscription message.
- **Given** I enter a valid email address in the cart-page subscription form, **when** I submit it, **then** the site shows a successful-subscription message.

## Cross-browser execution requirement

- **Given** any in-scope UI scenario, **when** the test suite is run at a 1920 × 1080 viewport, **then** the scenario is executed on the current stable desktop version of Google Chrome and Microsoft Edge.
- Record the outcome separately for each browser so a pass in one browser does not mask a failure in the other.

## Cross-form validation requirements

- Required fields are: registration fields listed under REQ-002; email and password for login; name, email, subject and message for Contact Us; name, email and review for product review; and email for newsletter subscription.
- Address 2, Company, marketing checkboxes and the Contact Us attachment are optional.
- Email fields must use the basic `local-part@domain.tld` format. Invalid email formats block submission.
- A form must block submission when a required field is missing or invalid and show “This field is required” for missing values or “Enter a valid email address” for invalid email formats. The site retains its existing messages for duplicate registration and invalid login.
- Forms submit successfully when all required fields contain valid values.
- Registration passwords must be at least 8 characters and contain at least one letter, one number, one uppercase letter and one special character. A special character is any printable, non-whitespace, non-alphanumeric ASCII punctuation or symbol.

## Sample checkout values

Use these fixed values only in the practice checkout form:

- Name on card: `Test User`
- Card number: `4111111111111111`
- CVC: `123`
- Expiration: `12/2030`

These are synthetic test values. Verify the practice site's order confirmation only; no real payment or external transaction is expected.

## Test-data constraints

- Use synthetic names, email addresses, addresses and other profile information.
- Use only approved synthetic payment test values; never enter real card or personal information.
- Delete accounts created for a test after the scenario when cleanup is supported and does not invalidate the scenario under test.

## Source links

- [Automation Exercise home page](https://automationexercise.com/)
- [Published UI test scenarios](https://automationexercise.com/test_cases)
