// John Johnson — student implementation of the polynomial processor.
// Extracted from the completed ASU coursework; course framework is separate.
#include <iostream>
#include <cstdlib>
#include <algorithm>
#include "parser.h"

using namespace std;

Parser::Parser() {
    for (int i = 0; i < 6; i++) {
        requested_tasks[i] = false;
    }
    task1_listed = false;
    next_input_index = 0;
}

void Parser::record_task_number(int taskNum) {
    if (taskNum >= 1 && taskNum <= 5) {
        requested_tasks[taskNum] = true;
        if (taskNum == 1) {
            task1_listed = true;
        }
    }
}

bool Parser::has_semantic_error() {
    return !duplicate_decl_lines.empty() || !invalid_monomial_lines.empty() || !undeclared_poly_lines.empty() || !wrong_arg_count_lines.empty();
}

void Parser::report_semantic_error_and_exit() {
    if (!duplicate_decl_lines.empty()) {
        sort(duplicate_decl_lines.begin(), duplicate_decl_lines.end());
        cout << "Semantic Error Code DMT-12:";
        for (int i = 0; i < (int) duplicate_decl_lines.size(); i++) {
            cout << " " << duplicate_decl_lines[i];
        }
        cout << " " << endl;
        exit(0);
    }

    if (!invalid_monomial_lines.empty()) {
        sort(invalid_monomial_lines.begin(), invalid_monomial_lines.end());
        cout << "Semantic Error Code IM-4:";
        for (int i = 0; i < (int) invalid_monomial_lines.size(); i++) {
            cout << " " << invalid_monomial_lines[i];
        }
        cout << " " << endl;
        exit(0);
    }

    if (!undeclared_poly_lines.empty()) {
        sort(undeclared_poly_lines.begin(), undeclared_poly_lines.end());
        cout << "Semantic Error Code AUP-13:";
        for (int i = 0; i < (int) undeclared_poly_lines.size(); i++) {
            cout << " " << undeclared_poly_lines[i];
        }
        cout << " " << endl;
        exit(0);
    }

    if (!wrong_arg_count_lines.empty()) {
        sort(wrong_arg_count_lines.begin(), wrong_arg_count_lines.end());
        cout << "Semantic Error Code NA-7:";
        for (int i = 0; i < (int) wrong_arg_count_lines.size(); i++) {
            cout << " " << wrong_arg_count_lines[i];
        }
        cout << " " << endl;
        exit(0);
    }
}

void Parser::parse_program() {
    parse_tasks_section();
    parse_poly_section();
    parse_execute_section();
    parse_inputs_section();
    expect(END_OF_FILE);
}

void Parser::parse_tasks_section() {
    expect(TASKS);
    parse_num_list();
}

void Parser::parse_num_list() {
    Token token = expect(NUM);
    int taskNum = stoi(token.lexeme);
    record_task_number(taskNum);

    Token nextToken = lexer.peek(1);
    if (nextToken.token_type == NUM) {
        parse_num_list();
    }
}

void Parser::parse_poly_section() {
    expect(POLY);
    parse_poly_decl_list();
}

void Parser::parse_poly_decl_list() {
    PolyDecl decl = parse_poly_decl();
    polynomials.push_back(decl);

    Token token = lexer.peek(1);
    if (token.token_type == ID) {
        parse_poly_decl_list();
    }
}

PolyDecl Parser::parse_poly_decl() {
    PolyDecl decl;
    decl.header = parse_poly_header();
    current_header = decl.header;
    current_poly_index = (int) polynomials.size();

    for (int i = 0; i < (int) polynomials.size(); i++) {
        if (polynomials[i].header.name.lexeme == decl.header.name.lexeme) {
            duplicate_decl_lines.push_back(decl.header.name.line_no);
            break;
        }
    }

    expect(EQUAL);
    parse_poly_body(decl.body);
    expect(SEMICOLON);
    return decl;
}

PolyHeader Parser::parse_poly_header() {
    PolyHeader header;
    header.name = parse_poly_name();
    header.has_explicit_params = false;

    Token token = lexer.peek(1);
    if (token.token_type == LPAREN) {
        header.has_explicit_params = true;
        expect(LPAREN);
        header.params = parse_id_list();
        expect(RPAREN);
    }

    else {
        Token default_param;
        default_param.lexeme = "x";
        default_param.token_type = ID;
        default_param.line_no = header.name.line_no;
        header.params.push_back(default_param);
    }

    return header;
}

Token Parser::parse_poly_name() {
    return expect(ID);
}

vector<Token> Parser::parse_id_list() {
    vector<Token> ids;
    ids.push_back(expect(ID));

    Token token = lexer.peek(1);
    if (token.token_type == COMMA) {
        expect(COMMA);
        vector<Token> rest = parse_id_list();
        ids.insert(ids.end(), rest.begin(), rest.end());
    }

    return ids;
}



// Polynomial body parsing

void Parser::parse_poly_body(std::vector<TermNode>& body) {
    parse_term_list(body, true);
}

void Parser::parse_term_list(std::vector<TermNode>& term_list, bool first_term) {
    TermNode term;
    term.op = OP_PLUS;

    if (!first_term) { 
        Token token = lexer.peek(1);
        if (token.token_type == PLUS) {
            expect(PLUS);
            term.op = OP_PLUS;
        }
        else if (token.token_type == MINUS) {
            expect(MINUS);
            term.op = OP_MINUS;
        }
        else { 
            syntax_error();
        }
    }

    parse_term(term);
    term_list.push_back(term);

    Token nextToken = lexer.peek(1);
    if (nextToken.token_type == PLUS || nextToken.token_type == MINUS) {
        parse_term_list(term_list, false);
    }
}

void Parser::parse_add_operator() {
    Token token = lexer.peek(1);
    if (token.token_type == PLUS) {
        expect(PLUS);
    }

    else if (token.token_type == MINUS) {
        expect(MINUS);
    }
    
    else {
        syntax_error();
    }
}

void Parser::parse_term(TermNode& term) {
    Token token = lexer.peek(1);

    term.coefficient = 1;
    term.monomial_list.assign(current_header.params.size(), 0);
    term.parenthesized_list.clear();

    if (token.token_type == NUM) {
        term.coefficient = parse_coefficient();

        Token nextToken = lexer.peek(1);
        if (nextToken.token_type == ID) {
            term.kind = MONOMIAL_LIST_KIND;
            parse_monomial_list(term.monomial_list);
        }
        else if (nextToken.token_type == LPAREN) {
            term.kind = PAREN_LIST_KIND;
            parse_parenthesized_list(term.parenthesized_list);
        }
        else {
            term.kind = MONOMIAL_LIST_KIND;
        }
    }
    else if (token.token_type == ID) {
        term.kind = MONOMIAL_LIST_KIND;
        parse_monomial_list(term.monomial_list);
    }
    else if (token.token_type == LPAREN) {
        term.kind = PAREN_LIST_KIND;
        parse_parenthesized_list(term.parenthesized_list);
    }
    else {
        syntax_error();
    }
}

void Parser::parse_monomial_list(std::vector<int>& monomial_list) {
    MonomialInfo monomial = parse_monomial();
    int index = get_param_index(monomial.id.lexeme);

    if (index != -1) {

        monomial_list[index] += monomial.exponent;
    }

    Token token = lexer.peek(1);
    if (token.token_type == ID) {
        parse_monomial_list(monomial_list);
    }
}

MonomialInfo Parser::parse_monomial() {
    MonomialInfo monomial;
    monomial.id = expect(ID);
    monomial.exponent = 1;

    bool isFound = false;
    for (int i = 0; i < (int) current_header.params.size(); i++) {
        if (current_header.params[i].lexeme == monomial.id.lexeme) {
            isFound = true;
            break;
        }
    }

    if (!isFound) {
        invalid_monomial_lines.push_back(monomial.id.line_no);
    }

    Token token = lexer.peek(1);
    if (token.token_type == POWER) {
        monomial.exponent = parse_exponent();
    }

    return monomial;
}

int Parser::parse_exponent() {
    expect(POWER);
    Token token = expect(NUM);
    return stoi(token.lexeme);
}

void Parser::parse_parenthesized_list(std::vector<std::vector<TermNode>>& parenthesized_list) {
    expect(LPAREN);
    std::vector<TermNode> one_term_list;
    parse_term_list(one_term_list, true);
    parenthesized_list.push_back(one_term_list);

    expect(RPAREN);
    Token token = lexer.peek(1);
    if (token.token_type == LPAREN) {
        parse_parenthesized_list(parenthesized_list);
    }

}

void Parser::parse_execute_section() {
    expect(EXECUTE);
    parse_statement_list();
}

void Parser::parse_statement_list() {
    parse_statement();

    Token token = lexer.peek(1);
    if (token.token_type == INPUT || token.token_type == OUTPUT || token.token_type == ID) {
        parse_statement_list();
    }
}

void Parser::parse_statement() {
    Token token = lexer.peek(1);
    if (token.token_type == INPUT) {
        parse_input_statement();
    }

    else if (token.token_type == OUTPUT) {
        parse_output_statement();
    }
    
    else if (token.token_type == ID) {
        parse_assign_statement();
    }

    else {
        syntax_error();
    }
}

void Parser::parse_input_statement() {
    expect(INPUT);
    Token name = expect(ID);
    expect(SEMICOLON);

    StatementNode statement;
    statement.type = INPUT_STMT;
    statement.variable_name = name.lexeme;
    statement.poly_eval = nullptr;
    statements.push_back(statement);
}

void Parser::parse_output_statement() {
    expect(OUTPUT);
    Token name = expect(ID);
    expect(SEMICOLON);

    StatementNode statement;
    statement.type = OUTPUT_STMT;
    statement.variable_name = name.lexeme;
    statement.poly_eval = nullptr;
    statements.push_back(statement);
}

void Parser::parse_assign_statement() {
    Token name = expect(ID);
    expect(EQUAL);
    PolyEvalNode* eval = parse_poly_evaluation();
    expect(SEMICOLON);

    StatementNode statement;
    statement.type = ASSIGN_STMT;
    statement.variable_name = name.lexeme;
    statement.poly_eval = eval;
    statements.push_back(statement);

}

PolyEvalNode* Parser::parse_poly_evaluation() {
    Token polyName = parse_poly_name();
    int polyIndex = find_poly_index(polyName.lexeme);

    PolyEvalNode* eval = new PolyEvalNode();
    eval->poly_name = polyName.lexeme;

    expect(LPAREN);
    eval->arguments = parse_argument_list();
    expect(RPAREN);

    if (polyIndex == -1) {
        undeclared_poly_lines.push_back(polyName.line_no);
    }
    else {
        int expectedArgCount = (int) polynomials[polyIndex].header.params.size();
        int actualArgCount = (int) eval->arguments.size();
        if (actualArgCount != expectedArgCount) {
            wrong_arg_count_lines.push_back(polyName.line_no);
        }
    }

    return eval;
}

int Parser::find_poly_index(const std::string& name) {
    for (int i = 0; i < (int) polynomials.size(); i++) {
        if (polynomials[i].header.name.lexeme == name) {
            return i;
        }
    }
    return -1;
}

std::vector<ArgumentNode> Parser::parse_argument_list() {
    std::vector<ArgumentNode> arguments;
    arguments.push_back(parse_argument());

    Token token = lexer.peek(1);
    if (token.token_type == COMMA) {
        expect(COMMA);
        std::vector<ArgumentNode> rest = parse_argument_list();
        arguments.insert(arguments.end(), rest.begin(), rest.end());
    }

    return arguments;
}

int Parser::get_param_index(const std::string& name) {
    for (int i = 0; i < (int) current_header.params.size(); i++) {
        if (current_header.params[i].lexeme == name) {
            return i;
        }
    }
    return -1;
}

ArgumentNode Parser::parse_argument() {
    ArgumentNode argument;
    argument.is_number = false;
    argument.number_values = 0;
    argument.id_name = "";
    argument.is_poly_eval = false;
    argument.poly_eval = nullptr;

    Token token1 = lexer.peek(1);

    if (token1.token_type == NUM) {
        Token numberToken = expect(NUM);
        argument.is_number = true;
        argument.number_values = stoi(numberToken.lexeme);
    }
    else if (token1.token_type == ID) {
        Token token2 = lexer.peek(2);
        if (token2.token_type == LPAREN) {
            argument.is_poly_eval = true;
            argument.poly_eval = parse_poly_evaluation();
        }
        else {
            Token idToken = expect(ID);
            argument.id_name = idToken.lexeme;
        }
    }
    else {
        syntax_error();
    }

    return argument;
}

void Parser::parse_inputs_num_list() {
    Token token = expect(NUM);
    input_values.push_back(stoi(token.lexeme));

    Token nextToken = lexer.peek(1);
    if (nextToken.token_type == NUM) {
        parse_inputs_num_list();
    }
}

void Parser::parse_inputs_section() {
    expect(INPUTS);
    parse_inputs_num_list();
}

void Parser::finalize_task1() {
    if (has_semantic_error()) {
        if (requested_tasks[1]) {
            report_semantic_error_and_exit();
        }
        else {
            exit(0);
        }
    }
}

int Parser::parse_coefficient() {
    Token token = expect(NUM);
    return stoi(token.lexeme);
}

int Parser::get_memory_index(const std::string& name) {
    for (int i = 0; i < (int) memory_names.size(); i++) {
        if (memory_names[i] == name) {
            return i;
        }
    }

    memory_names.push_back(name);
    memory_values.push_back(0);
    return (int) memory_names.size() - 1;
}

int Parser::get_memory_value(const std::string& name) {
    int index = get_memory_index(name);
    return memory_values[index];
}

void Parser::set_memory_value(const std::string& name, int value) {
    int index = get_memory_index(name);
    memory_values[index] = value;
}

int Parser::power_int(int base, int exponent) {
    int result = 1;
    for (int i = 0; i < exponent; i++) {
        result *= base;
    }
    return result;
}

int Parser::evaluate_argument(const ArgumentNode& argument) {
    if (argument.is_number) {
        return argument.number_values;
    }
    if (argument.is_poly_eval) {
        return evaluate_poly_evaluation(argument.poly_eval);
    }
    return get_memory_value(argument.id_name);
}

int Parser::evaluate_term_value(const TermNode& term, const PolyHeader& header, const std::vector<int>& arg_values) {
    if (term.kind == MONOMIAL_LIST_KIND) {
        int value = term.coefficient;
        for (int i = 0; i < (int) term.monomial_list.size(); i++) {
            value *= power_int(arg_values[i], term.monomial_list[i]);
        }
        return value;
    }

    int value = term.coefficient;
    for (int i = 0; i < (int) term.parenthesized_list.size(); i++) {
        value *= evaluate_term_list_value(term.parenthesized_list[i], header, arg_values);
    }
    return value;
}

int Parser::evaluate_term_list_value(const std::vector<TermNode>& term_list, const PolyHeader& header, const std::vector<int>& arg_values) {
    int total = 0;
    for (int i = 0; i < (int) term_list.size(); i++) {
        int value = evaluate_term_value(term_list[i], header, arg_values);
        if (term_list[i].op == OP_MINUS) {
            total -= value;
        }

        else {
            total += value;
        }
    }
    return total;
}

int Parser::evaluate_poly_evaluation(PolyEvalNode* poly_eval) {
    int polyIndex = find_poly_index(poly_eval->poly_name);
    const PolyDecl& decl = polynomials[polyIndex];

    std::vector<int> arg_values;
    for (int i = 0; i < (int) poly_eval->arguments.size(); i++) {
        arg_values.push_back(evaluate_argument(poly_eval->arguments[i]));
    }
    return evaluate_term_list_value(decl.body, decl.header, arg_values);
}

void Parser::execute_task2() {
    next_input_index = 0;
    for (int i = 0; i < (int) statements.size(); i++) {
        if (statements[i].type == INPUT_STMT) {
            int value = 0;
            if (next_input_index < (int) input_values.size()) {
                value = input_values[next_input_index];
                next_input_index++;
            }
            set_memory_value(statements[i].variable_name, value);
        }
        else if (statements[i].type == OUTPUT_STMT) {
            cout << get_memory_value(statements[i].variable_name) << endl;
        }
        else if (statements[i].type == ASSIGN_STMT) {
            int value = evaluate_poly_evaluation(statements[i].poly_eval);
            set_memory_value(statements[i].variable_name, value);
        }
    }
}

void Parser::print_poly_header(const PolyHeader& header) {
    cout << header.name.lexeme;

    if (header.has_explicit_params) {
        cout << "(";
        for (int i = 0; i < (int) header.params.size(); i++) {
            if (i > 0) {
                cout << ",";
            }
            cout << header.params[i].lexeme;
        }
        cout << ")";
    }
}

void Parser::print_monomial_list(const std::vector<int>& monomial_list, const std::vector<Token>& params) {
    bool printedAny = false;

    for (int i = 0; i < (int) monomial_list.size(); i++) {
        int exponent = monomial_list[i];
        if (exponent > 0) {
            if (printedAny) {
                cout << " ";
            }
            cout << params[i].lexeme;
            if (exponent != 1) {
                cout << "^" << exponent;
            }
            printedAny = true;
        }
    }

    if (!printedAny) {
        cout << "1";
    }
}

void Parser::print_parenthesized_list(const std::vector<std::vector<TermNode>>& parenthesized_list, const std::vector<Token>& params) {
    for (int i = 0; i < (int) parenthesized_list.size(); i++) {
        cout << "(";
        print_term_list(parenthesized_list[i], params);
        cout << ")";
    }
}

void Parser::print_term(const TermNode& term, const std::vector<Token>& params, bool first_term) {
    if (first_term) {
        if (term.op == OP_MINUS) {
            cout << "- ";
        }
    }
    else {
        if (term.op == OP_PLUS) {
            cout << " + ";
        }
        else {
            cout << " - ";
        }
    }

    if (term.kind == MONOMIAL_LIST_KIND) {
        bool isConstant = true;
        for (int i = 0; i < (int) term.monomial_list.size(); i++) {
            if (term.monomial_list[i] != 0) {
                isConstant = false;
                break;
            }
        }

        if (isConstant) {
            cout << term.coefficient;
        }
        else {
            if (term.coefficient != 1) {
                cout << term.coefficient << " ";
            }
            print_monomial_list(term.monomial_list, params);
        }
    }
    else {
        if (term.coefficient != 1) {
            cout << term.coefficient << " ";
        }
        print_parenthesized_list(term.parenthesized_list, params);
    }
}

void Parser::print_term_list(const std::vector<TermNode>& term_list, const std::vector<Token>& params) {
    for (int i = 0; i < (int) term_list.size(); i++) {
        print_term(term_list[i], params, i == 0);
    }
}

void Parser::execute_task3() {
    cout << "POLY - SORTED MONOMIAL LISTS" << endl;

    for (int i = 0; i < (int) polynomials.size(); i++) {
        cout << "\t";
        print_poly_header(polynomials[i].header);
        cout << " = ";
        print_term_list(polynomials[i].body, polynomials[i].header.params);
        cout << ";" << endl;
    }
}

bool Parser::same_monomial_list(const std::vector<int>& first, const std::vector<int>& second) {
    if (first.size() != second.size()) {
        return false;
    }

    for (int i = 0; i < (int) first.size(); i++) {
        if (first[i] != second[i]) {
            return false;
        }
    }

    return true;
}

void Parser::combine_parenthesized_lists(std::vector<std::vector<TermNode>>& parenthesized_list) {
    for (int i = 0; i < (int) parenthesized_list.size(); i++) {
        combine_like_terms(parenthesized_list[i]);
    }
}

void Parser::combine_like_terms(std::vector<TermNode>& term_list) {
    std::vector<TermNode> combinedTerms;

    for (int i = 0; i < (int) term_list.size(); i++) {
        TermNode currentNode = term_list[i];

        if (currentNode.kind == PAREN_LIST_KIND) {
            combine_parenthesized_lists(currentNode.parenthesized_list);
            combinedTerms.push_back(currentNode);
            continue;
        }

        int signedCoefficient = currentNode.coefficient;
        if (currentNode.op == OP_MINUS) {
            signedCoefficient = -signedCoefficient;
        }

        int matchIndex = -1;
        for (int j = 0; j < (int) combinedTerms.size(); j++) {
            if (combinedTerms[j].kind == MONOMIAL_LIST_KIND &&
                same_monomial_list(combinedTerms[j].monomial_list, currentNode.monomial_list)) {
                matchIndex = j;
                break;
            }
        }

        if (matchIndex == -1) {
            combinedTerms.push_back(currentNode);
        }
        else {
            int existingSigned = combinedTerms[matchIndex].coefficient;
            if (combinedTerms[matchIndex].op == OP_MINUS) {
                existingSigned = -existingSigned;
            }

            int total = existingSigned + signedCoefficient;

            if (total < 0) {
                combinedTerms[matchIndex].op = OP_MINUS;
                combinedTerms[matchIndex].coefficient = -total;
            }
            else {
                combinedTerms[matchIndex].op = OP_PLUS;
                combinedTerms[matchIndex].coefficient = total;
            }
        }
    }

    std::vector<TermNode> cleanedTerms;
    for (int i = 0; i < (int) combinedTerms.size(); i++) {
        if (combinedTerms[i].kind == MONOMIAL_LIST_KIND &&
            combinedTerms[i].coefficient == 0) {
            continue;
        }
        cleanedTerms.push_back(combinedTerms[i]);
    }

    if (cleanedTerms.empty()) {
        TermNode zeroTerm;
        zeroTerm.kind = MONOMIAL_LIST_KIND;
        zeroTerm.op = OP_PLUS;
        zeroTerm.coefficient = 0;
        zeroTerm.monomial_list.assign(current_header.params.size(), 0);
        zeroTerm.parenthesized_list.clear();
        cleanedTerms.push_back(zeroTerm);
    }

    term_list = cleanedTerms;
}

void Parser::execute_task4() {
    cout << "POLY - COMBINED MONOMIAL LISTS" << endl;

    for (int i = 0; i < (int) polynomials.size(); i++) {
        std::vector<TermNode> currentBody = polynomials[i].body;
        current_header = polynomials[i].header;

        combine_like_terms(currentBody);

        cout << "\t";
        print_poly_header(polynomials[i].header);
        cout << " = ";
        print_term_list(currentBody, polynomials[i].header.params);
        cout << ";" << endl;
    }
}

int Parser::signed_value(const TermNode& term) {
    if (term.op == OP_MINUS) {
        return -term.coefficient;
    }
    return term.coefficient;
}

TermNode Parser::make_term_from_signed(int signed_coeff, const std::vector<int>& monomial_list) {
    TermNode term;
    term.kind = MONOMIAL_LIST_KIND;
    term.parenthesized_list.clear();
    term.monomial_list = monomial_list;

    if (signed_coeff < 0) {
        term.op = OP_MINUS;
        term.coefficient = -signed_coeff;
    }
    else {
        term.op = OP_PLUS;
        term.coefficient = signed_coeff;
    }

    return term;
}

std::vector<TermNode> Parser::multiply_term_lists(const std::vector<TermNode>& left, const std::vector<TermNode>& right) {
    std::vector<TermNode> result;

    for (int i = 0; i < (int) left.size(); i++) {
        for (int j = 0; j < (int) right.size(); j++) {
            int leftSigned = signed_value(left[i]);
            int rightSigned = signed_value(right[j]);
            int productCoeff = leftSigned * rightSigned;

            std::vector<int> newMonomialList(left[i].monomial_list.size(), 0);
            for (int k = 0; k < (int) newMonomialList.size(); k++) {
                newMonomialList[k] = left[i].monomial_list[k] + right[j].monomial_list[k];
            }

            result.push_back(make_term_from_signed(productCoeff, newMonomialList));
        }
    }

    return result;
}

std::vector<TermNode> Parser::expand_term(const TermNode& term) {
    if (term.kind == MONOMIAL_LIST_KIND) {
        std::vector<TermNode> single;
        single.push_back(term);
        return single;
    }

    std::vector<int> zeroMonomial(current_header.params.size(), 0);
    std::vector<TermNode> expanded;
    expanded.push_back(make_term_from_signed(signed_value(term), zeroMonomial));

    for (int i = 0; i < (int) term.parenthesized_list.size(); i++) {
        std::vector<TermNode> factorExpansion = expand_term_list(term.parenthesized_list[i]);
        expanded = multiply_term_lists(expanded, factorExpansion);
    }

    return expanded;
}

std::vector<TermNode> Parser::expand_term_list(const std::vector<TermNode>& term_list) {
    std::vector<TermNode> expandedAll;

    for (int i = 0; i < (int) term_list.size(); i++) {
        std::vector<TermNode> expandedTerm = expand_term(term_list[i]);
        for (int j = 0; j < (int) expandedTerm.size(); j++) {
            expandedAll.push_back(expandedTerm[j]);
        }
    }

    return expandedAll;
}

static int task5_degree(const TermNode& term) {
    int total = 0;
    for (int i = 0; i < (int) term.monomial_list.size(); i++) {
        total += term.monomial_list[i];
    }
    return total;
}

static bool task5_before(const TermNode& a, const TermNode& b) {
    int degreeA = task5_degree(a);
    int degreeB = task5_degree(b);

    if (degreeA != degreeB) {
        return degreeA > degreeB;
    }

    for (int i = 0; i < (int) a.monomial_list.size(); i++) {
        if (a.monomial_list[i] != b.monomial_list[i]) {
            return a.monomial_list[i] > b.monomial_list[i];
        }
    }

    return false;
}

void Parser::execute_task5() {
    cout << "POLY - EXPANDED" << endl;

    for (int i = 0; i < (int) polynomials.size(); i++) {
        current_header = polynomials[i].header;

        std::vector<TermNode> expandedBody = expand_term_list(polynomials[i].body);
        combine_like_terms(expandedBody);
        sort(expandedBody.begin(), expandedBody.end(), task5_before);

        cout << "\t";
        print_poly_header(polynomials[i].header);
        cout << " = ";
        print_term_list(expandedBody, polynomials[i].header.params);
        cout << ";" << endl;
    }
}

void Parser::execute_requested_tasks() {
    if (requested_tasks[2]) {
        execute_task2();
    }
    if (requested_tasks[3]) {
        execute_task3();
    }
    if (requested_tasks[4]) {
        execute_task4();
    }
    if (requested_tasks[5]) {
        execute_task5();
    }
}
