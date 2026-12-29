#include <iostream>
#include <vector>
#include <map>
#include <string>
#include <cstdlib>

#include "lexer.h"
#include "execute.h"

using namespace std;
map<string, int> location_table;
LexicalAnalyzer lexer;

//Parser helpers
void syntax_error() {
    cout << "SYNTAX ERROR" << endl;
    exit(1);
}

Token expect(TokenType expected_type) {
    Token token = lexer.GetToken();
    if (token.token_type != expected_type) {
        syntax_error();
    }
    return token;
}

bool is_statement_start(TokenType type) {
    return type == ID || type == INPUT || type == OUTPUT || type == IF || type  == WHILE || type == SWITCH || type == FOR;
}

//Memory management and location helper functions

//This is for the declared variables in the var section; returning the location of the variable in memory
int get_location(const string& name) {
    if (location_table.find(name) == location_table.end()) {
        location_table[name] = next_available;
        mem[next_available] = 0; //initialisation to 0
        next_available++;
    }
    return location_table[name];
}

//This will be for the numeric constants that are used in IR
int make_constant(int value) {
    int location = next_available;
    mem[next_available] = value;
    next_available++;
    return location;
}

//Declarations
void parse_id_list();
void parse_num_list();
void parse_inputs();
void parse_var_section();

InstructionNode* parse_body();
InstructionNode* parse_stmt();
InstructionNode* parse_stmt_list();

InstructionNode* parse_assign_stmt();
InstructionNode* parse_input_stmt();
InstructionNode* parse_output_stmt();
InstructionNode* parse_if_stmt();
InstructionNode* parse_while_stmt();
InstructionNode* parse_switch_stmt();
InstructionNode* parse_for_stmt();

void parse_condition(InstructionNode* instructionNode);
InstructionNode* parse_case_list(int switchVarLoc, InstructionNode* endNoop);
InstructionNode* parse_case(int switchVarLoc, InstructionNode* endNoop);
InstructionNode* parse_default_case();
InstructionNode* get_tail(InstructionNode* head);

int parse_primary();

ArithmeticOperatorType parse_op();
ConditionalOperatorType  parse_relop();
InstructionNode* make_noop_node();

//Helpers for the Linked List which walks to the final node in the instruction
InstructionNode* get_tail(InstructionNode* head) {
    if (head == nullptr) {
        return nullptr;
    }

    InstructionNode* currentNode = head;
    while (currentNode->next != nullptr) {
        currentNode = currentNode->next;
    }

    return currentNode;
}

//parses through the var section body and inpute (basiclaly just the id list followed by a semicolon)
void parse_var_section() {
    parse_id_list();
    expect(SEMICOLON);
}

//This parses through one or more variable names and stores each one properly in the location table
void parse_id_list() {
    Token tokenID = expect(ID);
    get_location(tokenID.lexeme);

    Token nextToken = lexer.peek(1);
    if (nextToken.token_type == COMMA) {
        expect(COMMA);
        parse_id_list();
    }
}

//This reads the trailing input values and stores them in the the provided inputs vector
void parse_num_list() {
    Token numToken = expect(NUM);
    inputs.push_back(stoi(numToken.lexeme));

    Token nextToken = lexer.peek(1);
    if (nextToken.token_type == NUM) {
        parse_num_list();
    }
}

//parses the input number list at the end of the programme
void parse_inputs() {
    parse_num_list();
}

//this is a body for the brace wrapped statement list
InstructionNode* parse_body() {
    expect(LBRACE);
    InstructionNode* body = parse_stmt_list();
    expect(RBRACE);
    return body;
}

//This function parses through a sequence of statements and then links them together in a linked list format
InstructionNode* parse_stmt_list() {
    InstructionNode* firstNode = parse_stmt();
    Token next = lexer.peek(1);
    if (is_statement_start(next.token_type)) {
        InstructionNode* restOfList = parse_stmt_list();

        if (firstNode == nullptr) {
            return restOfList;
        }

        InstructionNode* tail = get_tail(firstNode);
        tail->next = restOfList;
    }
    return firstNode;
}

//This function decides the sort of statement that will come next
InstructionNode* parse_stmt() {
    Token next = lexer.peek(1);
    if (next.token_type == ID) {
        return parse_assign_stmt();
    }

    else if (next.token_type == INPUT) {
        return parse_input_stmt();
    }

    else if (next.token_type == OUTPUT) {
        return parse_output_stmt();
    }

    else if (next.token_type == IF) {
        return parse_if_stmt();
    }

    else if (next.token_type == WHILE) {
        return parse_while_stmt();
    } 

    else if (next.token_type == SWITCH) {
        return parse_switch_stmt();
    }

    else if (next.token_type == FOR) {
        return parse_for_stmt();
    }    

    syntax_error();
    return nullptr;
}

//Parsing through simple statements 

//Thsi builds up an assign instruction node which supports single primary/binary arithmetic expression
InstructionNode* parse_assign_stmt() {
    Token lhs = expect(ID);
    expect(EQUAL);

    InstructionNode* instructionNode = new InstructionNode;
    instructionNode->type = ASSIGN;
    instructionNode->next = nullptr;

    instructionNode->assign_inst.lhs_loc = get_location(lhs.lexeme);
    instructionNode->assign_inst.op1_loc = parse_primary();
    instructionNode->assign_inst.op2_loc = -1;
    instructionNode->assign_inst.op = OPERATOR_NONE;

    Token nextToken = lexer.peek(1);
    if (nextToken.token_type == PLUS || nextToken.token_type == MINUS || nextToken.token_type == MULT || nextToken.token_type == DIV) {
        instructionNode->assign_inst.op = parse_op();
        instructionNode->assign_inst.op2_loc = parse_primary();
    }

    expect(SEMICOLON);
    return instructionNode;
}

//This function will build an input insdtruction node
InstructionNode* parse_input_stmt() {
    expect(INPUT);
    Token tokenID = expect(ID);
    expect(SEMICOLON);

    InstructionNode* instructionNode = new InstructionNode;
    instructionNode->type = IN;
    instructionNode->input_inst.var_loc = get_location(tokenID.lexeme);
    instructionNode->next = nullptr;

    return instructionNode;
}

//builds the output statement for the instruction node
InstructionNode* parse_output_stmt() {
    expect(OUTPUT);
    Token tokenID = expect(ID);
    expect(SEMICOLON);

    InstructionNode* instructionNode = new InstructionNode;
    instructionNode->type = OUT;
    instructionNode->output_inst.var_loc = get_location(tokenID.lexeme);
    instructionNode->next = nullptr;

    return instructionNode;
}

//parsing control flow statements
//this will build the if shape utilising a cjmp and a noop target
InstructionNode* parse_if_stmt() {
    expect(IF);
    InstructionNode* instructionNode = new InstructionNode;
    instructionNode->type = CJMP;

    parse_condition(instructionNode);
    instructionNode->next = parse_body();

    InstructionNode* noopNode = make_noop_node();
    InstructionNode* bodyTail = get_tail(instructionNode->next);
    bodyTail->next = noopNode;

    instructionNode->cjmp_inst.target = noopNode;
    return instructionNode;
}

//this will buuild the while  shape utilising the cjmp, body, jmp back, then noop
InstructionNode* parse_while_stmt() {
    expect(WHILE);

    InstructionNode* instructionNode = new InstructionNode;
    instructionNode->type = CJMP;
    parse_condition(instructionNode);
    
    instructionNode->next = parse_body();

    InstructionNode* jumpNode = new InstructionNode;
    jumpNode->type = JMP;
    jumpNode->jmp_inst.target = instructionNode;
    jumpNode->next = nullptr;
    InstructionNode* noopNode = make_noop_node();
    InstructionNode* bodyTail = get_tail(instructionNode->next);
    bodyTail->next = jumpNode;
    jumpNode->next = noopNode;

    instructionNode->cjmp_inst.target = noopNode;

    return instructionNode;
}

//this is the main entry point used by the execute.cc file
//this will parse vars, body, then go through the trailing input values
InstructionNode* parse_Generate_Intermediate_Representation() {
    parse_var_section();
    InstructionNode* programme = parse_body();
    parse_inputs();
    return programme;
}

//these are the functions for parsing the expression pieces

//this will parse the primary expressions which are either variables or numeric constants, it will return the location of the variable or constant for the IR to use in the assign instruction
//the ids will also map to variable locations and numbers are stored as constants
int parse_primary() {
    Token token = lexer.peek(1);

    if (token.token_type == ID) {
        Token tokenID = expect(ID);
        return get_location(tokenID.lexeme);
    }

    else if (token.token_type == NUM) {
        Token numToken = expect(NUM);
        return make_constant(stoi(numToken.lexeme));
    }

    syntax_error();
    return -1;
}

//this function will parse the arithmetic operator for the assignment statements, it will return the operator type for the IR to use in the assign instruction
ArithmeticOperatorType parse_op() {
    Token token = lexer.GetToken();
    if (token.token_type == PLUS) {
        return OPERATOR_PLUS;
    }
    else if (token.token_type == MINUS) {
        return OPERATOR_MINUS;
    }

    else if (token.token_type == MULT) { 
        return OPERATOR_MULT;
    }
    
    else if (token.token_type == DIV) {
        return OPERATOR_DIV;
    }

    syntax_error();
    return OPERATOR_NONE;
}

//parses the relational operators utilisied within the conditions
ConditionalOperatorType parse_relop() {
    Token token = lexer.GetToken();

    if (token.token_type == GREATER) {
        return CONDITION_GREATER;
    }

    else if (token.token_type == LESS) {
        return CONDITION_LESS;
    }

    else if (token.token_type == NOTEQUAL) {
        return CONDITION_NOTEQUAL;
    }

    syntax_error();
    return CONDITION_GREATER;
}

//fulfills the cjmp conditions
void parse_condition(InstructionNode* instructionNode) {
    instructionNode->cjmp_inst.op1_loc = parse_primary();
    instructionNode->cjmp_inst.condition_op = parse_relop();
    instructionNode->cjmp_inst.op2_loc = parse_primary();
}

//this will make the noop node used up as a join point
InstructionNode* make_noop_node() {
    InstructionNode* noopNode = new InstructionNode;
    noopNode->type = NOOP;
    noopNode->next = nullptr;
    return noopNode;
}
//parsing switch statements
//Check each case is handled proerly as a cjmp which skips ahead if the value doesn't match properly
InstructionNode* parse_case(int switchVarLoc, InstructionNode* endNoop) {
    expect(CASE);
    Token numToken = expect(NUM);
    expect(COLON);

    int caseLocation = make_constant(stoi(numToken.lexeme));
    
    InstructionNode* cjmpNode = new InstructionNode;
    cjmpNode->type = CJMP;
    cjmpNode->cjmp_inst.condition_op = CONDITION_NOTEQUAL;
    cjmpNode->cjmp_inst.op1_loc = switchVarLoc;
    cjmpNode->cjmp_inst.op2_loc = caseLocation;

    InstructionNode* body = parse_body();
    cjmpNode->cjmp_inst.target = body;

    InstructionNode* jump = new InstructionNode;
    jump->type = JMP;
    jump->jmp_inst.target = endNoop;
    jump->next = nullptr;

    InstructionNode* bodyTail = get_tail(body);
    bodyTail->next = jump;
    cjmpNode->next = nullptr;
    return cjmpNode;
}

//brings together the first and  subsequent case blocks
InstructionNode* parse_case_list(int switchVarLoc, InstructionNode* endNoop) {
    InstructionNode* firstCase = parse_case(switchVarLoc, endNoop);

    if (lexer.peek(1).token_type == CASE) {
        InstructionNode* restCases = parse_case_list(switchVarLoc, endNoop);
        firstCase->next = restCases;
    }

    return firstCase;
}

//this is the parse statement for the default branch body
InstructionNode* parse_default_case() {
    expect(DEFAULT);
    expect(COLON);
    return parse_body();
}

//builds the switching chain and also the default case if it exists, then go onto the last noop
InstructionNode* parse_switch_stmt() {
    expect(SWITCH);
    Token switchVariable = expect(ID);
    int switchVarLoc = get_location(switchVariable.lexeme);
    expect(LBRACE);

    InstructionNode* endNoop = make_noop_node();
    InstructionNode* firstCase = parse_case_list(switchVarLoc, endNoop);

    InstructionNode* current = firstCase;
    while (current->next != nullptr) {
        current = current->next;
    }

    if (lexer.peek(1).token_type == DEFAULT) {
        InstructionNode* defaultBody = parse_default_case();
        current->next = defaultBody;

        InstructionNode* defaultTail = get_tail(defaultBody);
        defaultTail->next = endNoop;
    }
    else {
        current->next = endNoop;
    }

    expect(RBRACE);
    return firstCase;
}

//This function builds the IR with a for loop, follows the behaviour as the init while condition then updates
InstructionNode* parse_for_stmt() {
    expect(FOR);
    expect(LPAREN);

    InstructionNode* initialiseAssn = parse_assign_stmt();
    InstructionNode* cjmpNode = new InstructionNode;
    cjmpNode->type = CJMP;
    parse_condition(cjmpNode);
    expect(SEMICOLON);

    InstructionNode* updateAssignment = parse_assign_stmt();
    expect(RPAREN);
    
    InstructionNode* body = parse_body();
    cjmpNode->next = body;

    InstructionNode* bodyTail = get_tail(body);
    bodyTail->next = updateAssignment;
    InstructionNode* updateTail = get_tail(updateAssignment);
    
    InstructionNode* jumpPrev = new InstructionNode;
    jumpPrev->type = JMP;
    jumpPrev->jmp_inst.target = cjmpNode;
    jumpPrev->next = nullptr;

    updateTail->next = jumpPrev;

    InstructionNode* endNoop = make_noop_node();
    jumpPrev->next = endNoop;
    cjmpNode->cjmp_inst.target = endNoop;
    InstructionNode* initTail = get_tail(initialiseAssn);
    initTail->next = cjmpNode;

    return initialiseAssn;
}



