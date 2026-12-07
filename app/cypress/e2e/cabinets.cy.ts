describe('cabinet control', () => {
  beforeEach(() => cy.visit('/'));
  it('shows three live cabinets', () => {
    cy.get('[data-testid=row]').should('have.length', 3);
  });
  it('changes a cabinet angle end to end', () => {
    cy.get('[data-testid=input-cab1]').clear().type('4.5');
    cy.get('[data-testid=set-cab1]').click();
    cy.get('[data-testid=angle-cab1]', { timeout: 5000 }).should('contain.text', '4.5');
  });
  it('shows an error for an invalid angle', () => {
    cy.get('[data-testid=input-cab1]').clear().type('99');
    cy.get('[data-testid=set-cab1]').click();
    cy.get('[data-testid=error-cab1]').should('contain.text', 'Angle');
  });
});
