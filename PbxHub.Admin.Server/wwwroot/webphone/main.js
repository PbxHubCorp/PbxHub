(window["webpackJsonp"] = window["webpackJsonp"] || []).push([["main"],{

/***/ 0:
/*!***************************!*\
  !*** multi ./src/main.ts ***!
  \***************************/
/*! no static exports found */
/***/ (function(module, exports, __webpack_require__) {

module.exports = __webpack_require__(/*! E:\PbxHubPhone\src\main.ts */"zUnb");


/***/ }),

/***/ "0ZBP":
/*!***********************************************!*\
  !*** ./src/app/effects/pbxcontrol.effects.ts ***!
  \***********************************************/
/*! exports provided: PbxControlEffects */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PbxControlEffects", function() { return PbxControlEffects; });
/* harmony import */ var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! tslib */ "mrSG");
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _ngrx_effects__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @ngrx/effects */ "9jGm");
/* harmony import */ var rxjs_operators__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! rxjs/operators */ "kU1M");
/* harmony import */ var rxjs__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! rxjs */ "qCKp");
/* harmony import */ var _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../actions/phonecontacts.actions */ "leLN");
/* harmony import */ var _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ../actions/phoneuser.actions */ "7qFf");
/* harmony import */ var _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! ../actions/messagehistories.actions */ "0ZPA");
/* harmony import */ var _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ../actions/messagecontacts.actions */ "CyWI");
/* harmony import */ var _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! ../actions/phonestate.actions */ "H+lm");
/* harmony import */ var _utilities_parse_utils__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! ../utilities/parse-utils */ "OEVN");
/* harmony import */ var _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! ../services/pbxcontrol.service */ "mH+t");














class PbxControlEffects {
    constructor(actions, pbxControlService) {
        this.actions = actions;
        this.pbxControlService = pbxControlService;
        this.userGetDirecotry = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_5__["ActionTypes"].LoadPhoneContactsBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])(() => {
            return this.pbxControlService.userGetDirecotry().pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                const items = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_10__["parseContact"])(data);
                return new _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_5__["LoadPhoneContactsSuccess"]({ contacts: items });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_5__["LoadPhoneContactsFailer"]({ error }))));
        }));
        this.userGetState = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_9__["ActionTypes"].LoadPhoneStateBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])((action) => {
            return this.pbxControlService.userGetState(action.payload.extension).pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                const state = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_10__["parseState"])(data);
                return new _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_9__["LoadPhoneStateSuccess"]({ phoneState: state });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_9__["LoadPhoneStateFailure"]({ error }))));
        }));
        this.webRtcDemo = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_6__["ActionTypes"].LoadPhoneUserBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])((action) => {
            return this.pbxControlService.webRtcDemo(action.payload.email).pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                const phoneUser = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_10__["parseWebRtcDemo"])(data);
                return new _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_6__["LoadPhoneUserSuccess"]({ user: phoneUser });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_6__["LoadPhoneUserFailure"]({ error }))));
        }));
        this.messageGetActiveConversations = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["ActionTypes"].LoadMessageContactsBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])(() => {
            return this.pbxControlService.messageGetActiveConversations().pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                const items = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_10__["parseMessageContact"])(data);
                return new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["LoadMessageContactsSuccess"]({ contacts: items });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["LoadMessageContactsFailure"]({ error }))));
        }));
        this.messageHideConversation = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["ActionTypes"].DeleteMessageContactBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])((action) => {
            return this.pbxControlService.messageHideConversation(action.payload.contact).pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                return new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["DeleteMessageContactSuccess"]({ contact: action.payload });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["DeleteMessageContactFailure"]({ error }))));
        }));
        this.messageActivateConversation = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["ActionTypes"].AddMessageContactBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])((action) => {
            return this.pbxControlService.messageActivateConversation(action.payload.contact).pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                return new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["AddMessageContactSuccess"]({ contact: action.payload });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_8__["AddMessageContactFailure"]({ error }))));
        }));
        this.messageGetMessages = this.actions.pipe(Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["ofType"])(_actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_7__["ActionTypes"].LoadMessageHistoriesBegin), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["switchMap"])((action) => {
            return this.pbxControlService.messageGetMessages(action.payload).pipe(Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["map"])(data => {
                const histories = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_10__["parseMessageHistories"])(data);
                return new _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_7__["LoadMessageHistoriesSuccess"]({ histories: histories });
            }), Object(rxjs_operators__WEBPACK_IMPORTED_MODULE_3__["catchError"])(error => Object(rxjs__WEBPACK_IMPORTED_MODULE_4__["of"])(new _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_7__["LoadMessageHistoriesFailure"]({ error }))));
        }));
    }
}
PbxControlEffects.ɵfac = function PbxControlEffects_Factory(t) { return new (t || PbxControlEffects)(_angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵinject"](_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Actions"]), _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵinject"](_services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_11__["PbxControlService"])); };
PbxControlEffects.ɵprov = _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineInjectable"]({ token: PbxControlEffects, factory: PbxControlEffects.ɵfac });
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "userGetDirecotry", void 0);
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "userGetState", void 0);
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "webRtcDemo", void 0);
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "messageGetActiveConversations", void 0);
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "messageHideConversation", void 0);
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "messageActivateConversation", void 0);
Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__decorate"])([
    Object(_ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Effect"])()
], PbxControlEffects.prototype, "messageGetMessages", void 0);
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵsetClassMetadata"](PbxControlEffects, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_1__["Injectable"]
    }], function () { return [{ type: _ngrx_effects__WEBPACK_IMPORTED_MODULE_2__["Actions"] }, { type: _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_11__["PbxControlService"] }]; }, { userGetDirecotry: [], userGetState: [], webRtcDemo: [], messageGetActiveConversations: [], messageHideConversation: [], messageActivateConversation: [], messageGetMessages: [] }); })();


/***/ }),

/***/ "0ZPA":
/*!*****************************************************!*\
  !*** ./src/app/actions/messagehistories.actions.ts ***!
  \*****************************************************/
/*! exports provided: ActionTypes, LoadMessageHistoriesBegin, LoadMessageHistoriesSuccess, LoadMessageHistoriesFailure, UpdateMessageHistories, AddMessageHistory */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "ActionTypes", function() { return ActionTypes; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadMessageHistoriesBegin", function() { return LoadMessageHistoriesBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadMessageHistoriesSuccess", function() { return LoadMessageHistoriesSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadMessageHistoriesFailure", function() { return LoadMessageHistoriesFailure; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "UpdateMessageHistories", function() { return UpdateMessageHistories; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AddMessageHistory", function() { return AddMessageHistory; });
var ActionTypes;
(function (ActionTypes) {
    ActionTypes["LoadMessageHistoriesBegin"] = "[MessageHistories] Load data begin";
    ActionTypes["LoadMessageHistoriesSuccess"] = "[MessageHistories] Load data success";
    ActionTypes["LoadMessageHistoriesFailure"] = "[MessageHistories] Load data failure";
    ActionTypes["UpdateMessageHistories"] = "[MessageHistories] Update data";
    ActionTypes["AddMessageHistory"] = "[MessageHistories] Add data";
})(ActionTypes || (ActionTypes = {}));
class LoadMessageHistoriesBegin {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadMessageHistoriesBegin;
    }
}
class LoadMessageHistoriesSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadMessageHistoriesSuccess;
    }
}
class LoadMessageHistoriesFailure {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadMessageHistoriesFailure;
    }
}
class UpdateMessageHistories {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.UpdateMessageHistories;
    }
}
class AddMessageHistory {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.AddMessageHistory;
    }
}


/***/ }),

/***/ "3OFG":
/*!***************************************************!*\
  !*** ./src/app/reducers/phonecontacts.reducer.ts ***!
  \***************************************************/
/*! exports provided: initialState, reducer, getPhoneContacts */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "initialState", function() { return initialState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "reducer", function() { return reducer; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getPhoneContacts", function() { return getPhoneContacts; });
/* harmony import */ var _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./../actions/phonecontacts.actions */ "leLN");

const initialState = {
    contacts: [],
    loading: false,
    error: null
};
function reducer(state = initialState, action) {
    switch (action.type) {
        case _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneContactsBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneContactsSuccess: {
            return Object.assign(Object.assign({}, state), { loading: false, contacts: action.payload.contacts });
        }
        case _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneContactsFailer: {
            return Object.assign(Object.assign({}, state), { loading: false, error: action.payload.error });
        }
        default: {
            return state;
        }
    }
}
const getPhoneContacts = (state) => state.contacts;


/***/ }),

/***/ "4QAd":
/*!*********************************************************************!*\
  !*** ./src/app/components/phone-control/phone-control.component.ts ***!
  \*********************************************************************/
/*! exports provided: PhoneControlComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PhoneControlComponent", function() { return PhoneControlComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common */ "ofXK");
/* harmony import */ var _dial_pad_dial_pad_component__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../dial-pad/dial-pad.component */ "kXkJ");




class PhoneControlComponent {
    constructor() {
        this.hold = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.mute = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.dnd = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.hangupCall = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.makeCall = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.changeNumber = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.clickNumber = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
    }
    ngOnInit() { }
    onHold() {
        this.hold.emit(!this.holdToggle);
    }
    onMute() {
        this.mute.emit(!this.muteToggle);
    }
    onDnd() {
        this.dnd.emit();
    }
    onHangupCall() {
        this.hangupCall.emit();
    }
    onMakeCall() {
        this.makeCall.emit();
    }
    onChangeNumber(value) {
        this.changeNumber.emit(value);
    }
    onClickNumber(toneNum) {
        this.clickNumber.emit(toneNum);
    }
}
PhoneControlComponent.ɵfac = function PhoneControlComponent_Factory(t) { return new (t || PhoneControlComponent)(); };
PhoneControlComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: PhoneControlComponent, selectors: [["app-phone-control"]], inputs: { dndStatus: "dndStatus", holdBtnDisabled: "holdBtnDisabled", muteBtnDisabled: "muteBtnDisabled", dndBtnDisabled: "dndBtnDisabled", beginBtnDisabled: "beginBtnDisabled", endBtnDisabled: "endBtnDisabled", holdToggle: "holdToggle", muteToggle: "muteToggle", phoneContacts: "phoneContacts" }, outputs: { hold: "hold", mute: "mute", dnd: "dnd", hangupCall: "hangupCall", makeCall: "makeCall", changeNumber: "changeNumber", clickNumber: "clickNumber" }, decls: 16, vars: 10, consts: [[1, "col"], [1, "row", "btns-panel"], ["id", "hold-btn", 1, "btn", "btn-fill", "phone-ctrlbtn-small", 3, "disabled", "click"], ["id", "mute-btn", 1, "btn", "btn-fill", "phone-ctrlbtn-small", 3, "disabled", "click"], ["id", "dnd-btn", 1, "btn", "btn-fill", "phone-ctrlbtn-small", 3, "ngClass", "disabled", "click"], [1, "row"], [1, "btns-panel"], ["id", "end-call", 1, "btn", "btn-fill", "btn-danger", "call-btn", 3, "disabled", "click"], [1, "fas", "fa-phone-slash"], [2, "position", "relative", 3, "phoneContacts", "clickNumberEvent", "changeNumberEvent"], ["id", "begin-call", 1, "btn", "btn-fill", "btn-success", "call-btn", 3, "disabled", "click"], [1, "fas", "fa-phone-alt"]], template: function PhoneControlComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "button", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function PhoneControlComponent_Template_button_click_2_listener() { return ctx.onHold(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "button", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function PhoneControlComponent_Template_button_click_4_listener() { return ctx.onMute(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "button", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function PhoneControlComponent_Template_button_click_6_listener() { return ctx.onDnd(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](8, "div", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](9, "div", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "button", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function PhoneControlComponent_Template_button_click_10_listener() { return ctx.onHangupCall(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](11, "i", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](12, "app-dial-pad", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("clickNumberEvent", function PhoneControlComponent_Template_app_dial_pad_clickNumberEvent_12_listener($event) { return ctx.onClickNumber($event); })("changeNumberEvent", function PhoneControlComponent_Template_app_dial_pad_changeNumberEvent_12_listener($event) { return ctx.onChangeNumber($event); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](13, "div", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](14, "button", 10);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function PhoneControlComponent_Template_button_click_14_listener() { return ctx.onMakeCall(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](15, "i", 11);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.holdBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.holdToggle ? "Unhold" : "Hold");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.muteBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.muteToggle ? "Unmute" : "Mute");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", ctx.dndStatus ? "btn-danger" : "btn-success")("disabled", ctx.dndBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.dndStatus ? "DND ON" : "DND OFF");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.endBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("phoneContacts", ctx.phoneContacts);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.beginBtnDisabled);
    } }, directives: [_angular_common__WEBPACK_IMPORTED_MODULE_1__["NgClass"], _dial_pad_dial_pad_component__WEBPACK_IMPORTED_MODULE_2__["DialPadComponent"]], styles: [".phone-ctrlbtn-small[_ngcontent-%COMP%] {\n  width: 50px;\n}\n\n.call-btn[_ngcontent-%COMP%] {\n  width: 30px;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxwaG9uZS1jb250cm9sLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0UsV0FBQTtBQUNGOztBQUVBO0VBQ0UsV0FBQTtBQUNGIiwiZmlsZSI6InBob25lLWNvbnRyb2wuY29tcG9uZW50LnNjc3MiLCJzb3VyY2VzQ29udGVudCI6WyIucGhvbmUtY3RybGJ0bi1zbWFsbCB7XHJcbiAgd2lkdGg6IDUwcHg7XHJcbn1cclxuXHJcbi5jYWxsLWJ0biB7XHJcbiAgd2lkdGg6IDMwcHg7XHJcbn0iXX0= */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](PhoneControlComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-phone-control',
                templateUrl: './phone-control.component.html',
                styleUrls: ['./phone-control.component.scss']
            }]
    }], function () { return []; }, { hold: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], mute: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], dnd: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], hangupCall: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], makeCall: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], changeNumber: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], clickNumber: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], dndStatus: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], holdBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], muteBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], dndBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], beginBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], endBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], holdToggle: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], muteToggle: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], phoneContacts: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }] }); })();


/***/ }),

/***/ "5iaO":
/*!*****************************************************************!*\
  !*** ./src/app/components/popup-phone/popup-phone.component.ts ***!
  \*****************************************************************/
/*! exports provided: PopupPhoneComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PopupPhoneComponent", function() { return PopupPhoneComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _environments_environment__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../../environments/environment */ "AytR");
/* harmony import */ var _utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../../utilities/ui-utils */ "vQMo");
/* harmony import */ var _utilities_platform_web_end_user__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../../utilities/platform/web/end-user */ "guWf");
/* harmony import */ var _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ../../services/pbxcontrol.service */ "mH+t");
/* harmony import */ var _utilities_parse_utils__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../../utilities/parse-utils */ "OEVN");
/* harmony import */ var _utilities_sound_meter__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ../../utilities/sound-meter */ "mQzw");
/* harmony import */ var _user_info_user_info_component__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! ../user-info/user-info.component */ "hrvI");
/* harmony import */ var _line_info_line_info_component__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ../line-info/line-info.component */ "hOYA");
/* harmony import */ var _phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! ../phone-control/phone-control.component */ "4QAd");
/* harmony import */ var _misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! ../misc-control/misc-control.component */ "QBJJ");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! @angular/common */ "ofXK");
/* harmony import */ var _message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(/*! ../message-panel/message-panel.component */ "T66i");















function PopupPhoneComponent_app_message_panel_11_Template(rf, ctx) { if (rf & 1) {
    const _r2 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "app-message-panel", 12);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("changeSelExtension", function PopupPhoneComponent_app_message_panel_11_Template_app_message_panel_changeSelExtension_0_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r1.onChangeSelExtension($event); })("sendMessage", function PopupPhoneComponent_app_message_panel_11_Template_app_message_panel_sendMessage_0_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r3 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r3.onSendMessage($event); })("hidePanel", function PopupPhoneComponent_app_message_panel_11_Template_app_message_panel_hidePanel_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r4 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r4.onHideMessagePanel(); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("messageContacts", ctx_r0.messageContacts)("phoneContacts", ctx_r0.phoneContacts)("extensionsForReceived", ctx_r0.extensionsForReceived)("selectedExtension", ctx_r0.selectedExtension);
} }
const monitorTarget = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].monitorTarget;
const ringAudio = new Audio(`assets/sound/ring.mp3`);
const constraints = {
    audio: true,
    video: false
};
class PopupPhoneComponent {
    constructor(pbxControlService) {
        this.pbxControlService = pbxControlService;
        this.callerId = null;
        this.oldCallerId = null;
        this.callStatus = `Unregistered`;
        this.oldCallStatus = ``;
        this.registerStatus = false;
        this.selectLine = `1`;
        this.micLiveMeter = 100;
        this.receiverLiveMeter = 100;
        this.lineStatusOne = `CallerID Info`;
        this.lineStatusTwo = `CallerID Info`;
        this.dndStatus = false;
        this.holdBtnDisabled = true;
        this.muteBtnDisabled = true;
        this.dndBtnDisabled = true;
        this.beginBtnDisabled = true;
        this.endBtnDisabled = true;
        this.holdStatus = false;
        this.muteStatus = false;
        this.xferBtnDisabled = true;
        this.transferState = false;
        this.monitorBtnDisabled = true;
        this.messageBtnDisabled = true;
        this.confState = false;
        this.confBtnDisabled = true;
        this.isMessage = false;
        this.selectedExtension = ``;
        this.extensionsForReceived = [];
        this.receivedMessages = 0;
        this.messageContacts = [];
        this.phoneContacts = [];
        this.endUser = null;
        this.invitationState = false;
        this.targetNum = null;
        this.lineCount = 0;
        this._phoneUser = undefined;
        this._phoneInfo = undefined;
        this.micMeterRefresh = null;
        this.receiverMeterRefresh = null;
        this.userGetRefresh = null;
        this.localSoundMeter = undefined;
        this.remoteSoundMeter = undefined;
        this.audioContext = undefined;
        this.phoneUserSubscribe = null;
        this.webSocketServer = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].socketServer;
        this.hostURL = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].hostURL;
        this.userAgent = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].userAgent;
    }
    get phoneUser() {
        return this._phoneUser;
    }
    set phoneUser(phoneUser) {
        this._phoneUser = phoneUser;
    }
    get phoneInfo() {
        return this._phoneInfo;
    }
    set phoneInfo(phoneInfo) {
        this._phoneInfo = phoneInfo;
    }
    ngOnInit() {
        this.phoneInfo = JSON.parse(localStorage.getItem(`WebPhone`));
        if (this.phoneInfo) {
            this.webSocketServer = `wss://${this.phoneInfo.sipServer}:${this.phoneInfo.sipPort}`;
            this.hostURL = this.phoneInfo.sipServer;
            this.userAgent = this.phoneInfo.userAgent;
            localStorage.setItem(`user_name`, this.phoneInfo.sipUserName);
            this.connect();
        }
        else {
            this.webSocketServer = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].socketServer;
            this.hostURL = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].hostURL;
            this.userAgent = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].userAgent;
        }
    }
    // EndUser Callback functions
    makeServerConnectCallback() {
        return () => {
            console.log(`[${this.endUser.id}] connected`);
            this.callStatus = "Connected to Server";
        };
    }
    makeServerDisconnectCallback() {
        return (error) => {
            console.log(`[${this.endUser.id}] disconnected`);
            this.callStatus = "Disconnected";
            if (error) {
                console.error(`[${this.endUser.id}] Server disconnected.\n` + error.message);
            }
        };
    }
    makeRegisteredCallback() {
        return () => {
            console.log(`[${this.endUser.id}] registered`);
            this.userGetRefresh = setInterval(() => {
                this.pbxControlService.loadPhoneContacts();
            }, 3000);
            this.pbxControlService.getPhoneContacts().subscribe(phonecontacts => {
                this.phoneContacts = phonecontacts.contacts;
            });
            this.pbxControlService.loadMessageContacts();
            this.pbxControlService.getMessageContacts().subscribe(messagecontacts => {
                this.messageContacts = messagecontacts.contacts;
            });
            this.pbxControlService.toggleDnd().then(response => {
                //call twice because status get toggled when call api
                this.pbxControlService.toggleDnd().then(response => {
                    const dndStatus = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_5__["parseDnd"])(response);
                    this.dndStatus = dndStatus === _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["DndState"].Enabled ? true : false;
                });
            });
            this.registerStatus = true;
            this.callStatus = `Welcome ${this.phoneInfo.firstName} ${this.phoneInfo.lastName}`;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.dndBtnDisabled = false;
            this.beginBtnDisabled = false;
            this.endBtnDisabled = true;
            this.xferBtnDisabled = true;
            this.monitorBtnDisabled = false;
            this.messageBtnDisabled = false;
            this.confBtnDisabled = true;
        };
    }
    makeUnregisteredCallback() {
        return () => {
            console.log(`[${this.endUser.id}] unregistered`);
            clearInterval(this.userGetRefresh);
            localStorage.removeItem(`user_name`);
            localStorage.removeItem(`user_id`);
            this.pbxControlService.updatePhoneUser(null);
            this.phoneUser = null;
            this.phoneInfo = null;
            this.disconnect();
            this.callStatus = "Unregistered";
            this.registerStatus = false;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.dndBtnDisabled = true;
            this.beginBtnDisabled = true;
            this.endBtnDisabled = true;
            this.xferBtnDisabled = true;
            this.monitorBtnDisabled = true;
            this.messageBtnDisabled = true;
            this.confBtnDisabled = true;
        };
    }
    makeMessageReceivedCallback() {
        return (fromUser, messageStr) => {
            console.log(`[${this.endUser.id}] received message`);
            if (this.isMessage === false) {
                this.receivedMessages++;
            }
            if (this.extensionsForReceived.indexOf(fromUser) === -1 && this.selectedExtension !== fromUser) {
                this.extensionsForReceived.push(fromUser);
            }
            else if (this.selectedExtension === fromUser) {
                this.pbxControlService.addMessageHistory({
                    body: messageStr,
                    datetime: new Date(),
                    messageId: 0,
                    sent: false
                });
            }
            const activeContact = this.messageContacts.find(e => e.extension === fromUser);
            if (activeContact === undefined) {
                const phoneContact = this.phoneContacts.find(e => e.extension === fromUser);
                const addContact = {
                    extension: phoneContact.extension,
                    firstName: phoneContact.firstName,
                    lastName: phoneContact.lastName
                };
                this.pbxControlService.addMessageContact(addContact);
            }
        };
    }
    makeCallCreatedCallback() {
        return () => {
            console.log(`[${this.endUser.id}] call created`);
            this.callStatus = `Dialing`;
            this.lineCount = this.lineCount + 1;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.beginBtnDisabled = false;
            this.endBtnDisabled = false;
            this.xferBtnDisabled = true;
            this.confBtnDisabled = true;
        };
    }
    makeCallAnsweredCallback() {
        return () => {
            console.log(`[${this.endUser.id}] call answered`);
            ringAudio.pause();
            ringAudio.currentTime = 0;
            this.invitationState = false;
            this.callStatus = `Connected`;
            this.selectLine === `1` ? this.lineStatusOne = this.targetNum : this.lineStatusTwo = this.targetNum;
            this.holdBtnDisabled = false;
            this.muteBtnDisabled = false;
            this.beginBtnDisabled = this.confState === true ? false : true;
            this.endBtnDisabled = false;
            this.xferBtnDisabled = false;
            this.confBtnDisabled = false;
            var AudioContext = window.AudioContext;
            this.audioContext = new AudioContext();
            if (this.endUser.localMediaStream !== undefined) {
                this.handleMeterLocal(this.endUser.localMediaStream);
            }
            if (this.endUser.remoteMediaStream !== undefined) {
                this.handleMeterRemote(this.endUser.remoteMediaStream);
            }
        };
    }
    makeCallReceivedCallback() {
        return (displayName, target, autoAnswer) => {
            console.log(`[${this.endUser.id}] call received`);
            this.invitationState = true;
            this.targetNum = target;
            this.callerId = `${displayName} ${target}`;
            this.callStatus = `Ringing`;
            this.selectLine === `1` ? this.lineStatusOne = this.targetNum : this.lineStatusTwo = this.targetNum;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.beginBtnDisabled = false;
            this.endBtnDisabled = false;
            this.xferBtnDisabled = true;
            if (autoAnswer == true) {
                this.onMakeCall();
            }
            else {
                ringAudio.loop = true;
                ringAudio.autoplay = true;
                ringAudio.play();
            }
        };
    }
    makeCallHangupCallback() {
        return () => {
            console.log(`[${this.endUser.id}] call hangup`);
            ringAudio.pause();
            ringAudio.currentTime = 0;
            this.invitationState = false;
            this.selectLine === `1` ? this.lineStatusOne = `CallerID Info` : this.lineStatusTwo = `CallerID Info`;
            this.lineCount = this.lineCount - 1;
            if (this.lineCount > 0) {
                this.selectLine = this.selectLine === `1` ? `2` : `1`;
                this.changeLine(this.selectLine);
                if (this.transferState === true) {
                    this.transferState = false;
                }
            }
            else {
                this.callerId = ``;
                this.callStatus = `Call Ended`;
                this.holdBtnDisabled = true;
                this.muteBtnDisabled = true;
                this.beginBtnDisabled = false;
                this.endBtnDisabled = true;
                this.xferBtnDisabled = true;
                this.confBtnDisabled = true;
                this.handleMeterStop();
            }
        };
    }
    makeCallHoldCallback() {
        return (held, lineNumber) => {
            console.log(`[${this.endUser.id}], [${lineNumber + 1}] call hold.`);
            this.holdStatus = this.endUser.isHeld();
            if (held == false) {
                var AudioContext = window.AudioContext;
                this.audioContext = new AudioContext();
                if (this.endUser.localMediaStream !== undefined) {
                    this.handleMeterLocal(this.endUser.localMediaStream);
                }
                if (this.endUser.remoteMediaStream !== undefined) {
                    this.handleMeterRemote(this.endUser.remoteMediaStream);
                }
            }
            else {
                this.handleMeterStop();
            }
        };
    }
    makeLineChangedCallback() {
        return () => {
            console.log(`[${this.endUser.id}] line changed.`);
            this.callerId = this.oldCallerId;
            this.callStatus = this.oldCallerId;
            this.holdStatus = this.endUser.isHeld();
            this.muteStatus = this.endUser.isMuted();
            const sessionEstablished = this.endUser.isEstablished();
            this.holdBtnDisabled = !sessionEstablished;
            this.muteBtnDisabled = !sessionEstablished;
            this.endBtnDisabled = !sessionEstablished;
            this.beginBtnDisabled = sessionEstablished;
            this.xferBtnDisabled = this.transferState;
            this.confBtnDisabled = this.confState;
        };
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // UserInfo Event Emitter
    onRegister() {
        let email = localStorage.getItem(`Email`);
        if (email.charAt(0) === '"' && email.charAt(email.length - 1) === '"') {
            email = email.substr(1, email.length - 2);
        }
        this.pbxControlService.loadPhoneUser(email);
        this.phoneUserSubscribe = this.pbxControlService.getPhoneUser().subscribe(userState => {
            this.phoneUser = userState.user;
            if (this.phoneUser) {
                // set user information to localstorage
                localStorage.setItem(`user_name`, this.phoneUser.authName);
                localStorage.setItem(`user_id`, this.phoneUser.clientId);
                this.connect();
            }
        });
    }
    onUnregister() {
        this.phoneUserSubscribe.unsubscribe();
        this.unregister();
    }
    connect() {
        const remoteAudio1 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`remoteAudio1`);
        const remoteAudio2 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`remoteAudio2`);
        const localAudio1 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`localAudio1`);
        const localAudio2 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`localAudio2`);
        const endUserOptions = {
            media: {
                constraints: constraints,
                local1: {
                    audio: localAudio1
                },
                local2: {
                    audio: localAudio2
                },
                remote1: {
                    audio: remoteAudio1
                },
                remote2: {
                    audio: remoteAudio2
                }
            },
            userAgentOptions: {
                authorizationPassword: this.phoneInfo.sipPassword,
                authorizationUsername: this.phoneInfo.sipUserName,
                forceRport: true,
                contactName: `${this.phoneInfo.firstName} ${this.phoneInfo.lastName}`,
                userAgentString: this.userAgent,
            },
            aor: `sip:${this.phoneInfo.extension.toString()}@${this.hostURL}`
        };
        this.endUser = new _utilities_platform_web_end_user__WEBPACK_IMPORTED_MODULE_3__["EndUser"](this.webSocketServer, endUserOptions);
        const delegate = {
            onCallCreated: this.makeCallCreatedCallback(),
            onCallAnswered: this.makeCallAnsweredCallback(),
            onCallReceived: this.makeCallReceivedCallback(),
            onCallHangup: this.makeCallHangupCallback(),
            onRegistered: this.makeRegisteredCallback(),
            onUnregistered: this.makeUnregisteredCallback(),
            onServerConnect: this.makeServerConnectCallback(),
            onServerDisconnect: this.makeServerDisconnectCallback(),
            onMessageReceived: this.makeMessageReceivedCallback(),
            onCallHold: this.makeCallHoldCallback(),
            onLineChanged: this.makeLineChangedCallback(),
        };
        this.endUser.delegate = delegate;
        this.endUser
            .connect()
            .then(() => {
            this.register();
        })
            .catch((error) => {
            console.error(`Failed to connect`);
            console.error(error);
        });
    }
    register() {
        this.endUser
            .register(undefined)
            .then(() => {
        })
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to register`);
            console.error(error);
        });
    }
    unregister() {
        this.endUser
            .unregister()
            .then(() => {
        })
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to unregister`);
            console.error(error);
        });
    }
    disconnect() {
        this.endUser
            .disconnect()
            .then(() => {
        })
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to disconnect`);
            console.error(error);
        });
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Phone Control Events Emitter
    onChangeNumber(value) {
        this.targetNum = value;
    }
    onHold(value) {
        if (this.endUser === null) {
            return;
        }
        if (value) {
            this.endUser.hold()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to hold call`);
                console.error(error);
            });
        }
        else {
            this.endUser.unhold()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to unhold call`);
                console.error(error);
            });
        }
    }
    onMute(value) {
        if (this.endUser === null) {
            return;
        }
        if (value) {
            this.endUser.mute();
            if (this.endUser.isMuted() === false) {
                console.error(`[${this.endUser.id}] failed to mute call`);
            }
        }
        else {
            this.endUser.unmute();
            if (this.endUser.isMuted() === true) {
                console.error(`[${this.endUser.id}] failed to unmute call`);
            }
        }
        this.muteStatus = this.endUser.isMuted();
    }
    onDnd() {
        this.pbxControlService.toggleDnd().then(response => {
            const dndStatus = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_5__["parseDnd"])(response);
            this.dndStatus = dndStatus === _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["DndState"].Enabled ? true : false;
        });
    }
    onHangupCall() {
        if (this.invitationState === true) {
            this.endUser
                .decline()
                .catch((err) => {
                console.error(`[${this.endUser.id}] failed to decline call`);
                console.error(err);
            });
        }
        else if (this.confState === true) {
            this.endUser
                .terminateConference()
                .then(() => {
                this.confState = false;
            })
                .catch((err) => {
                console.error(`Failed to terminate conference call`);
                console.error(err);
            });
        }
        else {
            this.endUser.hangup().catch((err) => {
                console.error(`Failed to hangup call`);
                console.error(err);
            });
        }
    }
    onMakeCall() {
        if (!this.endUser.registerer.registered) {
            console.error(`Failed to call, have to register`);
            return;
        }
        if (this.invitationState === true) {
            this.endUser
                .answer(undefined)
                .catch((err) => {
                console.error(`[${this.endUser.id}] failed to answer call`);
                console.error(err);
                return;
            });
        }
        else {
            const target = `sip:${this.targetNum}@${this.hostURL}`;
            this.endUser
                .call(target, undefined, {
                requestDelegate: {
                    onReject: (response) => {
                        console.warn(`[${this.endUser.id}] INVITE rejected`);
                        let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                        message += `Reason: ${response.message.reasonPhrase}\n`;
                        message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                        message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                        console.warn(message);
                    }
                }
            })
                .catch((err) => {
                console.error(`Failed to place call`);
                console.error(err);
                return;
            });
        }
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Misc Controller Events
    onMakeTransfer(completed) {
        if (completed === false) {
            const changeLineNumber = this.selectLine === `1` ? 1 : 0;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.endUser
                .initTransfer(changeLineNumber)
                .then(() => {
                this.transferState = true;
                return;
            })
                .catch((error) => {
                this.transferState = false;
                console.error(`[${this.endUser.id}] failed to change line`);
                console.error(error);
            });
        }
        else {
            this.transferState = false;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.lineCount = this.lineCount - 1;
            this.endUser
                .completeTransfer()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to complete transfer call`);
                console.error(error);
            });
        }
        return;
    }
    onMakeConference(completed) {
        if (completed === false) {
            const changeLineNumber = this.selectLine === `1` ? 1 : 0;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.endUser
                .initConference(changeLineNumber, undefined, {
                requestDelegate: {
                    onReject: (response) => {
                        console.warn(`[${this.endUser.id}] INVITE rejected`);
                        let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                        message += `Reason: ${response.message.reasonPhrase}\n`;
                        message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                        message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                        console.warn(message);
                    }
                }
            })
                .then(() => {
                this.confState = true;
                return;
            })
                .catch((error) => {
                this.confState = false;
                console.error(`[${this.endUser.id}] failed to change line`);
                console.error(error);
            });
        }
        else {
            this.endUser
                .completeConference(undefined, {
                requestDelegate: {
                    onReject: (response) => {
                        console.warn(`[${this.endUser.id}] INVITE rejected`);
                        let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                        message += `Reason: ${response.message.reasonPhrase}\n`;
                        message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                        message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                        console.warn(message);
                    }
                }
            })
                .then(() => {
                this.confState = false;
                return;
            })
                .catch((error) => {
                this.confState = false;
                console.error(`[${this.endUser.id}] failed to complete transfer call`);
                console.error(error);
            });
        }
        return;
    }
    onDialMonitor() {
        if (this.endUser === null) {
            return;
        }
        const target = `sip:${monitorTarget}@${this.hostURL}`;
        this.endUser
            .call(target, undefined, {
            requestDelegate: {
                onReject: (response) => {
                    console.warn(`[${this.endUser.id}] INVITE rejected`);
                    let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                    message += `Reason: ${response.message.reasonPhrase}\n`;
                    message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                    message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                    console.log(message);
                }
            }
        })
            .catch((err) => {
            console.error(`Failed to place call`);
            console.error(err);
            return;
        });
    }
    onMessageDialog() {
        this.isMessage = !this.isMessage;
        if (this.isMessage === true && window.innerWidth < 942) {
            window.resizeBy(622, 0);
        }
        if (this.isMessage === false && window.innerWidth > 320) {
            window.resizeBy(-622, 0);
        }
        this.receivedMessages = 0;
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Line Info Events
    changeLine(selectLine) {
        this.selectLine = selectLine;
        const lineNumber = this.selectLine === `1` ? 0 : 1;
        if (this.endUser === null) {
            return;
        }
        this.oldCallerId = this.callerId;
        this.oldCallStatus = this.callStatus;
        this.endUser
            .changeLine(lineNumber)
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to change line`);
            console.error(error);
        });
    }
    changeReceiverVolume(volume) {
        const remoteAudio = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`remoteAudio`);
        remoteAudio.volume = volume;
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Message Panel Events
    onSendMessage(messageObj) {
        const extensionNum = messageObj.extension;
        const messageStr = messageObj.message;
        if (this.endUser === null) {
            return;
        }
        const target = `sip:${extensionNum}@${this.hostURL}`;
        this.endUser
            .message(target, messageStr)
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to send message`);
            console.error(error);
        });
    }
    onChangeSelExtension(extension) {
        this.selectedExtension = extension;
    }
    onHideMessagePanel() {
        this.isMessage = false;
        this.receivedMessages = 0;
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    handleMeterLocal(stream) {
        this.localSoundMeter = new _utilities_sound_meter__WEBPACK_IMPORTED_MODULE_6__["LocalSoundMeter"](this.audioContext);
        this.localSoundMeter.connectToSource(stream, (e) => {
            this.micMeterRefresh = setInterval(() => {
                this.micLiveMeter = this.localSoundMeter.inputInstant;
            }, 1000 / 15);
        });
    }
    handleMeterRemote(stream) {
        this.remoteSoundMeter = new _utilities_sound_meter__WEBPACK_IMPORTED_MODULE_6__["RemoteSoundMeter"](this.audioContext);
        this.remoteSoundMeter.connectToSource(stream, (e) => {
            this.receiverMeterRefresh = setInterval(() => {
                this.receiverLiveMeter = this.remoteSoundMeter.calculateAudioLevels();
            }, 1000 / 15);
        });
    }
    handleMeterStop() {
        if (this.remoteSoundMeter !== undefined) {
            this.remoteSoundMeter.stop();
        }
        if (this.localSoundMeter !== undefined) {
            this.localSoundMeter.stop();
        }
        clearInterval(this.micMeterRefresh);
        clearInterval(this.receiverMeterRefresh);
        this.micLiveMeter = 100;
        this.receiverLiveMeter = 100;
    }
}
PopupPhoneComponent.ɵfac = function PopupPhoneComponent_Factory(t) { return new (t || PopupPhoneComponent)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdirectiveInject"](_services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["PbxControlService"])); };
PopupPhoneComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: PopupPhoneComponent, selectors: [["app-popup-phone"]], decls: 24, vars: 25, consts: [[1, "container-fluid"], [1, "col", "phone"], [1, "row"], [2, "width", "100%", 3, "callerId", "callStatus", "registerStatus", "register", "unregister"], [2, "width", "100%", 3, "selectLine", "micMeter", "receiverMeter", "lineStatusOne", "lineStatusTwo", "changeReceiverVolume", "changeLine"], [3, "holdBtnDisabled", "muteBtnDisabled", "dndBtnDisabled", "beginBtnDisabled", "endBtnDisabled", "dndStatus", "holdToggle", "muteToggle", "phoneContacts", "changeNumber", "hold", "mute", "dnd", "hangupCall", "makeCall"], [3, "transferState", "xferBtnDisabled", "monitorBtnDisabled", "messageBtnDisabled", "receivedMessages", "confState", "confBtnDisabled", "transfer", "monitor", "message", "conference"], [3, "messageContacts", "phoneContacts", "extensionsForReceived", "selectedExtension", "changeSelExtension", "sendMessage", "hidePanel", 4, "ngIf"], ["id", "remoteAudio1", "controls", "", "hidden", "", 2, "margin-top", "50px"], ["id", "remoteAudio2", "controls", "", "hidden", "", 2, "margin-top", "50px"], ["id", "localAudio1", "controls", "", "hidden", "", 2, "margin-top", "50px"], ["id", "localAudio2", "controls", "", "hidden", "", 2, "margin-top", "50px"], [3, "messageContacts", "phoneContacts", "extensionsForReceived", "selectedExtension", "changeSelExtension", "sendMessage", "hidePanel"]], template: function PopupPhoneComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "app-user-info", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("register", function PopupPhoneComponent_Template_app_user_info_register_3_listener() { return ctx.onRegister(); })("unregister", function PopupPhoneComponent_Template_app_user_info_unregister_3_listener() { return ctx.onUnregister(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "app-line-info", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("changeReceiverVolume", function PopupPhoneComponent_Template_app_line_info_changeReceiverVolume_5_listener($event) { return ctx.changeReceiverVolume($event); })("changeLine", function PopupPhoneComponent_Template_app_line_info_changeLine_5_listener($event) { return ctx.changeLine($event); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "app-phone-control", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("changeNumber", function PopupPhoneComponent_Template_app_phone_control_changeNumber_7_listener($event) { return ctx.onChangeNumber($event); })("hold", function PopupPhoneComponent_Template_app_phone_control_hold_7_listener($event) { return ctx.onHold($event); })("mute", function PopupPhoneComponent_Template_app_phone_control_mute_7_listener($event) { return ctx.onMute($event); })("dnd", function PopupPhoneComponent_Template_app_phone_control_dnd_7_listener() { return ctx.onDnd(); })("hangupCall", function PopupPhoneComponent_Template_app_phone_control_hangupCall_7_listener() { return ctx.onHangupCall(); })("makeCall", function PopupPhoneComponent_Template_app_phone_control_makeCall_7_listener() { return ctx.onMakeCall(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](8, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](9, "app-misc-control", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("transfer", function PopupPhoneComponent_Template_app_misc_control_transfer_9_listener($event) { return ctx.onMakeTransfer($event); })("monitor", function PopupPhoneComponent_Template_app_misc_control_monitor_9_listener() { return ctx.onDialMonitor(); })("message", function PopupPhoneComponent_Template_app_misc_control_message_9_listener() { return ctx.onMessageDialog(); })("conference", function PopupPhoneComponent_Template_app_misc_control_conference_9_listener($event) { return ctx.onMakeConference($event); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "div");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](11, PopupPhoneComponent_app_message_panel_11_Template, 1, 4, "app-message-panel", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](12, "audio", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](13, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](14, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](15, "audio", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](16, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](17, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](18, "audio", 10);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](19, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](20, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](21, "audio", 11);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](22, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](23, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("callerId", ctx.callerId)("callStatus", ctx.callStatus)("registerStatus", ctx.registerStatus);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("selectLine", ctx.selectLine)("micMeter", ctx.micLiveMeter)("receiverMeter", ctx.receiverLiveMeter)("lineStatusOne", ctx.lineStatusOne)("lineStatusTwo", ctx.lineStatusTwo);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("holdBtnDisabled", ctx.holdBtnDisabled)("muteBtnDisabled", ctx.muteBtnDisabled)("dndBtnDisabled", ctx.dndBtnDisabled)("beginBtnDisabled", ctx.beginBtnDisabled)("endBtnDisabled", ctx.endBtnDisabled)("dndStatus", ctx.dndStatus)("holdToggle", ctx.holdStatus)("muteToggle", ctx.muteStatus)("phoneContacts", ctx.phoneContacts);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("transferState", ctx.transferState)("xferBtnDisabled", ctx.xferBtnDisabled)("monitorBtnDisabled", ctx.monitorBtnDisabled)("messageBtnDisabled", ctx.messageBtnDisabled)("receivedMessages", ctx.receivedMessages)("confState", ctx.confState)("confBtnDisabled", ctx.confBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", ctx.isMessage);
    } }, directives: [_user_info_user_info_component__WEBPACK_IMPORTED_MODULE_7__["UserInfoComponent"], _line_info_line_info_component__WEBPACK_IMPORTED_MODULE_8__["LineInfoComponent"], _phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_9__["PhoneControlComponent"], _misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_10__["MiscControlComponent"], _angular_common__WEBPACK_IMPORTED_MODULE_11__["NgIf"], _message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_12__["MessagePanelComponent"]], styles: [".container-fluid[_ngcontent-%COMP%] {\n  padding: 3px;\n  width: 320px;\n  margin: 0px;\n}\n\n.phone[_ngcontent-%COMP%] {\n  align-items: center;\n  background-color: #1d1d1d;\n  border: 2px solid #c5c5c5;\n  margin: 0;\n  font-size: 0.75rem;\n}\n\ndiv.row[_ngcontent-%COMP%] {\n  justify-content: center;\n  margin-left: 0px;\n  margin-right: 0px;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxwb3B1cC1waG9uZS5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNFLFlBQUE7RUFDQSxZQUFBO0VBQ0EsV0FBQTtBQUNGOztBQUVBO0VBQ0UsbUJBQUE7RUFDQSx5QkFBQTtFQUNBLHlCQUFBO0VBQ0EsU0FBQTtFQUNBLGtCQUFBO0FBQ0Y7O0FBRUE7RUFDRSx1QkFBQTtFQUNBLGdCQUFBO0VBQ0EsaUJBQUE7QUFDRiIsImZpbGUiOiJwb3B1cC1waG9uZS5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbIi5jb250YWluZXItZmx1aWQge1xyXG4gIHBhZGRpbmc6IDNweDtcclxuICB3aWR0aDogMzIwcHg7XHJcbiAgbWFyZ2luOiAwcHg7XHJcbn1cclxuXHJcbi5waG9uZSB7XHJcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICBiYWNrZ3JvdW5kLWNvbG9yOiAjMWQxZDFkO1xyXG4gIGJvcmRlcjogMnB4IHNvbGlkICNjNWM1YzU7XHJcbiAgbWFyZ2luOiAwO1xyXG4gIGZvbnQtc2l6ZTogMC43NXJlbTtcclxufVxyXG5cclxuZGl2LnJvdyB7XHJcbiAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgbWFyZ2luLWxlZnQ6IDBweDtcclxuICBtYXJnaW4tcmlnaHQ6IDBweDtcclxufSJdfQ== */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](PopupPhoneComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-popup-phone',
                templateUrl: './popup-phone.component.html',
                styleUrls: ['./popup-phone.component.scss']
            }]
    }], function () { return [{ type: _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["PbxControlService"] }]; }, null); })();


/***/ }),

/***/ "7qFf":
/*!**********************************************!*\
  !*** ./src/app/actions/phoneuser.actions.ts ***!
  \**********************************************/
/*! exports provided: ActionTypes, LoadPhoneUserBegin, LoadPhoneUserSuccess, LoadPhoneUserFailure, UpdatePhoneUserBegin */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "ActionTypes", function() { return ActionTypes; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneUserBegin", function() { return LoadPhoneUserBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneUserSuccess", function() { return LoadPhoneUserSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneUserFailure", function() { return LoadPhoneUserFailure; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "UpdatePhoneUserBegin", function() { return UpdatePhoneUserBegin; });
var ActionTypes;
(function (ActionTypes) {
    ActionTypes["LoadPhoneUserBegin"] = "[PhoneUser] Load data begin";
    ActionTypes["LoadPhoneUserSuccess"] = "[PhoneUser] Load data success";
    ActionTypes["LoadPhoneUserFailer"] = "[PhoneUser] Load data failure";
    ActionTypes["UpdatePhoneUserBegin"] = "[PhoneUser] Update data begin";
})(ActionTypes || (ActionTypes = {}));
class LoadPhoneUserBegin {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneUserBegin;
    }
}
class LoadPhoneUserSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneUserSuccess;
    }
}
class LoadPhoneUserFailure {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneUserFailer;
    }
}
class UpdatePhoneUserBegin {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.UpdatePhoneUserBegin;
    }
}


/***/ }),

/***/ "8bzH":
/*!**********************************************************************!*\
  !*** ./src/app/utilities/platform/web/end-user/end-user-delegate.ts ***!
  \**********************************************************************/
/*! no exports provided */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);



/***/ }),

/***/ "AytR":
/*!*****************************************!*\
  !*** ./src/environments/environment.ts ***!
  \*****************************************/
/*! exports provided: environment */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "environment", function() { return environment; });
// This file can be replaced during build by using the `fileReplacements` array.
// `ng build --prod` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.
const environment = {
    production: false,
    appName: `WebPhone`,
    socketServer: `wss://orfpbx3.cdyne.net:1443`,
    hostURL: `orfpbx3.cdyne.net`,
    userAgent: `Cdyne/WebRTC`,
    monitorTarget: `*5`,
    pbxServiceBaseURL: `https://orfpbx3.cdyne.net/pbxcontrol.svc/REST`
};
/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/dist/zone-error';  // Included with Angular CLI.


/***/ }),

/***/ "Bkfa":
/*!*****************************************************************!*\
  !*** ./src/app/components/phone-panel/phone-panel.component.ts ***!
  \*****************************************************************/
/*! exports provided: PhonePanelComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PhonePanelComponent", function() { return PhonePanelComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _environments_environment__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../../environments/environment */ "AytR");
/* harmony import */ var _utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../../utilities/ui-utils */ "vQMo");
/* harmony import */ var _utilities_platform_web_end_user__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../../utilities/platform/web/end-user */ "guWf");
/* harmony import */ var _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ../../services/pbxcontrol.service */ "mH+t");
/* harmony import */ var _utilities_parse_utils__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../../utilities/parse-utils */ "OEVN");
/* harmony import */ var _utilities_sound_meter__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ../../utilities/sound-meter */ "mQzw");
/* harmony import */ var _user_info_user_info_component__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! ../user-info/user-info.component */ "hrvI");
/* harmony import */ var _line_info_line_info_component__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ../line-info/line-info.component */ "hOYA");
/* harmony import */ var _phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! ../phone-control/phone-control.component */ "4QAd");
/* harmony import */ var _misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! ../misc-control/misc-control.component */ "QBJJ");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! @angular/common */ "ofXK");
/* harmony import */ var _message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(/*! ../message-panel/message-panel.component */ "T66i");















function PhonePanelComponent_app_message_panel_11_Template(rf, ctx) { if (rf & 1) {
    const _r2 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "app-message-panel", 15);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("changeSelExtension", function PhonePanelComponent_app_message_panel_11_Template_app_message_panel_changeSelExtension_0_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r1.onChangeSelExtension($event); })("sendMessage", function PhonePanelComponent_app_message_panel_11_Template_app_message_panel_sendMessage_0_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r3 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r3.onSendMessage($event); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("messageContacts", ctx_r0.messageContacts)("phoneContacts", ctx_r0.phoneContacts)("extensionsForReceived", ctx_r0.extensionsForReceived)("selectedExtension", ctx_r0.selectedExtension);
} }
const webSocketServer = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].socketServer;
const hostURL = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].hostURL;
const userAgent = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].userAgent;
const monitorTarget = _environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].monitorTarget;
const ringAudio = new Audio(`assets/sound/ring.mp3`);
const constraints = {
    audio: true,
    video: false
};
class PhonePanelComponent {
    constructor(pbxControlService) {
        this.pbxControlService = pbxControlService;
        this.callerId = null;
        this.oldCallerId = null;
        this.callStatus = `Unregistered`;
        this.oldCallStatus = ``;
        this.registerStatus = false;
        this.selectLine = `1`;
        this.micLiveMeter = 100;
        this.receiverLiveMeter = 100;
        this.lineStatusOne = `CallerID Info`;
        this.lineStatusTwo = `CallerID Info`;
        this.dndStatus = false;
        this.holdBtnDisabled = true;
        this.muteBtnDisabled = true;
        this.dndBtnDisabled = true;
        this.beginBtnDisabled = true;
        this.endBtnDisabled = true;
        this.holdStatus = false;
        this.muteStatus = false;
        this.xferBtnDisabled = true;
        this.transferState = false;
        this.monitorBtnDisabled = true;
        this.messageBtnDisabled = true;
        this.confState = false;
        this.confBtnDisabled = true;
        this.isMessage = false;
        this.selectedExtension = ``;
        this.extensionsForReceived = [];
        this.receivedMessages = 0;
        this.messageContacts = [];
        this.phoneContacts = [];
        this.endUser = null;
        this.invitationState = false;
        this.targetNum = null;
        this.lineCount = 0;
        this._phoneUser = undefined;
        this.micMeterRefresh = null;
        this.receiverMeterRefresh = null;
        this.userGetRefresh = null;
        this.localSoundMeter = undefined;
        this.remoteSoundMeter = undefined;
        this.audioContext = undefined;
        this.phoneUserSubscribe = null;
    }
    get phoneUser() {
        return this._phoneUser;
    }
    set phoneUser(phoneUser) {
        this._phoneUser = phoneUser;
    }
    ngOnInit() { }
    // EndUser Callback functions
    makeServerConnectCallback() {
        return () => {
            console.log(`[${this.endUser.id}] connected`);
            this.callStatus = "Connected to Server";
        };
    }
    makeServerDisconnectCallback() {
        return (error) => {
            console.log(`[${this.endUser.id}] disconnected`);
            this.callStatus = "Disconnected";
            if (error) {
                console.error(`[${this.endUser.id}] Server disconnected.\n` + error.message);
            }
        };
    }
    makeRegisteredCallback() {
        return () => {
            console.log(`[${this.endUser.id}] registered`);
            this.userGetRefresh = setInterval(() => {
                this.pbxControlService.loadPhoneContacts();
            }, 3000);
            this.pbxControlService.getPhoneContacts().subscribe(phonecontacts => {
                this.phoneContacts = phonecontacts.contacts;
            });
            this.pbxControlService.loadMessageContacts();
            this.pbxControlService.getMessageContacts().subscribe(messagecontacts => {
                this.messageContacts = messagecontacts.contacts;
            });
            this.pbxControlService.toggleDnd().then(response => {
                //call twice because status get toggled when call api
                this.pbxControlService.toggleDnd().then(response => {
                    const dndStatus = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_5__["parseDnd"])(response);
                    this.dndStatus = dndStatus === _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["DndState"].Enabled ? true : false;
                });
            });
            this.registerStatus = true;
            this.callStatus = `Welcome ` + this.phoneUser.displayName;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.dndBtnDisabled = false;
            this.beginBtnDisabled = false;
            this.endBtnDisabled = true;
            this.xferBtnDisabled = true;
            this.monitorBtnDisabled = false;
            this.messageBtnDisabled = false;
            this.confBtnDisabled = true;
        };
    }
    makeUnregisteredCallback() {
        return () => {
            console.log(`[${this.endUser.id}] unregistered`);
            clearInterval(this.userGetRefresh);
            localStorage.removeItem(`user_name`);
            localStorage.removeItem(`user_id`);
            this.pbxControlService.updatePhoneUser(null);
            this.phoneUser = null;
            this.disconnect();
            this.callStatus = "Unregistered";
            this.registerStatus = false;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.dndBtnDisabled = true;
            this.beginBtnDisabled = true;
            this.endBtnDisabled = true;
            this.xferBtnDisabled = true;
            this.monitorBtnDisabled = true;
            this.messageBtnDisabled = true;
            this.confBtnDisabled = true;
        };
    }
    makeMessageReceivedCallback() {
        return (fromUser, messageStr) => {
            console.log(`[${this.endUser.id}] received message`);
            if (this.isMessage === false) {
                this.receivedMessages++;
            }
            if (this.extensionsForReceived.indexOf(fromUser) === -1 && this.selectedExtension !== fromUser) {
                this.extensionsForReceived.push(fromUser);
            }
            else if (this.selectedExtension === fromUser) {
                this.pbxControlService.addMessageHistory({
                    body: messageStr,
                    datetime: new Date(),
                    messageId: 0,
                    sent: false
                });
            }
            const activeContact = this.messageContacts.find(e => e.extension === fromUser);
            if (activeContact === undefined) {
                const phoneContact = this.phoneContacts.find(e => e.extension === fromUser);
                const addContact = {
                    extension: phoneContact.extension,
                    firstName: phoneContact.firstName,
                    lastName: phoneContact.lastName
                };
                this.pbxControlService.addMessageContact(addContact);
            }
        };
    }
    makeCallCreatedCallback() {
        return () => {
            console.log(`[${this.endUser.id}] call created`);
            this.callStatus = `Dialing`;
            this.selectLine === `1` ? this.lineStatusOne = this.targetNum : this.lineStatusTwo = this.targetNum;
            this.lineCount = this.lineCount + 1;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.beginBtnDisabled = false;
            this.endBtnDisabled = false;
            this.xferBtnDisabled = true;
            this.confBtnDisabled = true;
        };
    }
    makeCallAnsweredCallback() {
        return () => {
            console.log(`[${this.endUser.id}] call answered`);
            ringAudio.pause();
            ringAudio.currentTime = 0;
            this.invitationState = false;
            this.callStatus = `Connected`;
            this.selectLine === `1` ? this.lineStatusOne = this.targetNum : this.lineStatusTwo = this.targetNum;
            this.holdBtnDisabled = false;
            this.muteBtnDisabled = false;
            this.beginBtnDisabled = true;
            this.endBtnDisabled = false;
            this.xferBtnDisabled = false;
            this.confBtnDisabled = false;
            var AudioContext = window.AudioContext;
            this.audioContext = new AudioContext();
            if (this.endUser.localMediaStream !== undefined) {
                this.handleMeterLocal(this.endUser.localMediaStream);
            }
            if (this.endUser.remoteMediaStream !== undefined) {
                this.handleMeterRemote(this.endUser.remoteMediaStream);
            }
        };
    }
    makeCallReceivedCallback() {
        return (displayName, target, autoAnswer) => {
            console.log(`[${this.endUser.id}] call received`);
            this.invitationState = true;
            this.targetNum = target;
            this.callerId = `${displayName} ${target}`;
            this.callStatus = `Ringing`;
            this.selectLine === `1` ? this.lineStatusOne = this.targetNum : this.lineStatusTwo = this.targetNum;
            this.holdBtnDisabled = true;
            this.muteBtnDisabled = true;
            this.beginBtnDisabled = false;
            this.endBtnDisabled = false;
            this.xferBtnDisabled = true;
            this.confBtnDisabled = true;
            if (autoAnswer == true) {
                this.onMakeCall();
            }
            else {
                ringAudio.loop = true;
                ringAudio.autoplay = true;
                ringAudio.play();
            }
        };
    }
    makeCallHangupCallback() {
        return () => {
            console.log(`[${this.endUser.id}] call hangup`);
            ringAudio.pause();
            ringAudio.currentTime = 0;
            this.invitationState = false;
            this.selectLine === `1` ? this.lineStatusOne = `CallerID Info` : this.lineStatusTwo = `CallerID Info`;
            this.lineCount = this.lineCount - 1;
            if (this.lineCount > 0) {
                this.selectLine = this.selectLine === `1` ? `2` : `1`;
                this.changeLine(this.selectLine);
                if (this.transferState === true) {
                    this.transferState = false;
                }
            }
            else {
                this.callerId = ``;
                this.callStatus = `Call Ended`;
                this.holdStatus = false;
                this.muteStatus = false;
                this.holdBtnDisabled = true;
                this.muteBtnDisabled = true;
                this.beginBtnDisabled = false;
                this.endBtnDisabled = true;
                this.xferBtnDisabled = true;
                this.confBtnDisabled = true;
                this.handleMeterStop();
            }
        };
    }
    makeCallHoldCallback() {
        return (held, lineNumber) => {
            console.log(`[${this.endUser.id}], [${lineNumber + 1}] call hold.`);
            this.holdStatus = this.endUser.isHeld();
            if (held == false) {
                var AudioContext = window.AudioContext;
                this.audioContext = new AudioContext();
                if (this.endUser.localMediaStream !== undefined) {
                    this.handleMeterLocal(this.endUser.localMediaStream);
                }
                if (this.endUser.remoteMediaStream !== undefined) {
                    this.handleMeterRemote(this.endUser.remoteMediaStream);
                }
            }
            else {
                this.handleMeterStop();
            }
        };
    }
    makeLineChangedCallback() {
        return () => {
            console.log(`[${this.endUser.id}] line changed.`);
            this.callerId = this.oldCallerId;
            this.callStatus = this.oldCallStatus;
            this.holdStatus = this.endUser.isHeld();
            this.muteStatus = this.endUser.isMuted();
            const sessionEstablished = this.endUser.isEstablished();
            this.holdBtnDisabled = !sessionEstablished;
            this.muteBtnDisabled = !sessionEstablished;
            this.endBtnDisabled = !sessionEstablished;
            this.beginBtnDisabled = sessionEstablished;
            this.xferBtnDisabled = this.transferState;
            this.confBtnDisabled = this.confState;
        };
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // UserInfo Event Emitter
    onRegister(email) {
        this.callStatus = "Registering";
        this.pbxControlService.loadPhoneUser(email);
        this.phoneUserSubscribe = this.pbxControlService.getPhoneUser().subscribe(userState => {
            this.phoneUser = userState.user;
            if (this.phoneUser) {
                // set user information to localstorage
                localStorage.setItem(`user_name`, this.phoneUser.authName);
                localStorage.setItem(`user_id`, this.phoneUser.clientId);
                this.connect();
            }
        });
    }
    onUnregister() {
        this.callStatus = "Unregistering";
        this.phoneUserSubscribe.unsubscribe();
        this.unregister();
    }
    connect() {
        const remoteAudio1 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`remoteAudio1`);
        const remoteAudio2 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`remoteAudio2`);
        const localAudio1 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`localAudio1`);
        const localAudio2 = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`localAudio2`);
        const endUserOptions = {
            media: {
                constraints: constraints,
                local1: {
                    audio: localAudio1
                },
                local2: {
                    audio: localAudio2
                },
                remote1: {
                    audio: remoteAudio1
                },
                remote2: {
                    audio: remoteAudio2
                }
            },
            userAgentOptions: {
                authorizationPassword: this.phoneUser.authPassword,
                authorizationUsername: this.phoneUser.authName,
                forceRport: true,
                contactName: this.phoneUser.displayName,
                userAgentString: userAgent,
            },
            aor: `sip:${this.phoneUser.extenNumber}@${hostURL}`
        };
        this.endUser = new _utilities_platform_web_end_user__WEBPACK_IMPORTED_MODULE_3__["EndUser"](webSocketServer, endUserOptions);
        const delegate = {
            onCallCreated: this.makeCallCreatedCallback(),
            onCallAnswered: this.makeCallAnsweredCallback(),
            onCallReceived: this.makeCallReceivedCallback(),
            onCallHangup: this.makeCallHangupCallback(),
            onRegistered: this.makeRegisteredCallback(),
            onUnregistered: this.makeUnregisteredCallback(),
            onServerConnect: this.makeServerConnectCallback(),
            onServerDisconnect: this.makeServerDisconnectCallback(),
            onMessageReceived: this.makeMessageReceivedCallback(),
            onCallHold: this.makeCallHoldCallback(),
            onLineChanged: this.makeLineChangedCallback(),
        };
        this.endUser.delegate = delegate;
        this.endUser
            .connect()
            .then(() => {
            this.register();
        })
            .catch((error) => {
            console.error(`Failed to connect`);
            console.error(error);
        });
    }
    register() {
        this.endUser
            .register(undefined)
            .then(() => {
        })
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to register`);
            console.error(error);
        });
    }
    unregister() {
        this.endUser
            .unregister()
            .then(() => {
        })
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to unregister`);
            console.error(error);
        });
    }
    disconnect() {
        this.endUser
            .disconnect()
            .then(() => {
        })
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to disconnect`);
            console.error(error);
        });
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Phone Control Events Emitter
    onChangeNumber(value) {
        this.targetNum = value;
    }
    onClickNumber(toneNum) {
        if (toneNum && this.endUser.isEstablished()) {
            this.endUser
                .sendDTMF(toneNum)
                .then(() => {
            })
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to send DTMF`);
                console.error(error);
            });
        }
    }
    onHold(value) {
        if (this.endUser === null) {
            return;
        }
        if (value) {
            this.endUser.hold()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to hold call`);
                console.error(error);
            });
        }
        else {
            this.endUser.unhold()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to unhold call`);
                console.error(error);
            });
        }
    }
    onMute(value) {
        if (this.endUser === null) {
            return;
        }
        if (value) {
            this.endUser.mute();
            if (this.endUser.isMuted() === false) {
                console.error(`[${this.endUser.id}] failed to mute call`);
            }
        }
        else {
            this.endUser.unmute();
            if (this.endUser.isMuted() === true) {
                console.error(`[${this.endUser.id}] failed to unmute call`);
            }
        }
        this.muteStatus = this.endUser.isMuted();
    }
    onDnd() {
        this.pbxControlService.toggleDnd().then(response => {
            const dndStatus = Object(_utilities_parse_utils__WEBPACK_IMPORTED_MODULE_5__["parseDnd"])(response);
            this.dndStatus = dndStatus === _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["DndState"].Enabled ? true : false;
        });
    }
    onHangupCall() {
        if (this.invitationState === true) {
            this.endUser
                .decline()
                .catch((err) => {
                console.error(`[${this.endUser.id}] failed to decline call`);
                console.error(err);
            });
        }
        else {
            this.endUser.hangup().catch((err) => {
                console.error(`Failed to hangup call`);
                console.error(err);
            });
        }
    }
    onMakeCall() {
        if (!this.endUser.registerer.registered) {
            console.error(`Failed to call, have to register`);
            return;
        }
        if (this.invitationState === true) {
            this.endUser
                .answer(undefined)
                .catch((err) => {
                console.error(`[${this.endUser.id}] failed to answer call`);
                console.error(err);
                return;
            });
        }
        else {
            const target = `sip:${this.targetNum}@${hostURL}`;
            if (this.transferState === true) {
                this.endUser
                    .makeTransfer(target, undefined, {
                    requestDelegate: {
                        onReject: (response) => {
                            console.warn(`[${this.endUser.id}] INVITE rejected`);
                            let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                            message += `Reason: ${response.message.reasonPhrase}\n`;
                            message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                            message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                            console.warn(message);
                            this.transferState = false;
                        }
                    }
                })
                    .catch((error) => {
                    console.error(`[${this.endUser.id}] failed to transfer call`);
                    console.error(error);
                    return;
                });
            }
            else if (this.confState === true) {
                this.endUser
                    .makeConference(target, undefined, {
                    requestDelegate: {
                        onReject: (response) => {
                            console.warn(`[${this.endUser.id}] INVITE rejected`);
                            let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                            message += `Reason: ${response.message.reasonPhrase}\n`;
                            message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                            message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                            console.warn(message);
                            this.confState = false;
                        }
                    }
                })
                    .catch((error) => {
                    console.error(`[${this.endUser.id}] failed to conference call`);
                    console.error(error);
                    return;
                });
            }
            else {
                this.endUser
                    .call(target, undefined, {
                    requestDelegate: {
                        onReject: (response) => {
                            console.warn(`[${this.endUser.id}] INVITE rejected`);
                            let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                            message += `Reason: ${response.message.reasonPhrase}\n`;
                            message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                            message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                            console.warn(message);
                        }
                    }
                })
                    .catch((err) => {
                    console.error(`Failed to place call`);
                    console.error(err);
                    return;
                });
            }
        }
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Misc Controller Events
    onMakeTransfer(completed) {
        if (completed === false) {
            const changeLineNumber = this.selectLine === `1` ? 1 : 0;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.endUser
                .initTransfer(changeLineNumber)
                .then(() => {
                this.transferState = true;
                return;
            })
                .catch((error) => {
                this.transferState = false;
                console.error(`[${this.endUser.id}] failed to change line`);
                console.error(error);
            });
        }
        else {
            this.transferState = false;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.lineCount = this.lineCount - 1;
            this.endUser
                .completeTransfer()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to complete transfer call`);
                console.error(error);
            });
        }
        return;
    }
    onMakeConference(completed) {
        if (completed === false) {
            const changeLineNumber = this.selectLine === `1` ? 1 : 0;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.endUser
                .initConference(changeLineNumber)
                .then(() => {
                this.confState = true;
                return;
            })
                .catch((error) => {
                this.transferState = false;
                console.error(`[${this.endUser.id}] failed to change line`);
                console.error(error);
            });
        }
        else {
            this.confState = false;
            this.selectLine = this.selectLine === `1` ? `2` : `1`;
            this.endUser
                .completeConference()
                .catch((error) => {
                console.error(`[${this.endUser.id}] failed to complete transfer call`);
                console.error(error);
            });
        }
        return;
    }
    onDialMonitor() {
        if (this.endUser === null) {
            return;
        }
        const target = `sip:${monitorTarget}@${hostURL}`;
        this.endUser
            .call(target, undefined, {
            requestDelegate: {
                onReject: (response) => {
                    console.warn(`[${this.endUser.id}] INVITE rejected`);
                    let message = `Session invitation to "${this.targetNum}" rejected.\n`;
                    message += `Reason: ${response.message.reasonPhrase}\n`;
                    message += `Perhaps "${this.targetNum}" is not connected or registered?\n`;
                    message += `Or perhaps "${this.targetNum}" did not grant access to video?\n`;
                    console.log(message);
                }
            }
        })
            .catch((err) => {
            console.error(`Failed to place call`);
            console.error(err);
            return;
        });
    }
    onMessageDialog() {
        this.isMessage = !this.isMessage;
        this.receivedMessages = 0;
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Line Info Events
    changeLine(selectLine) {
        this.selectLine = selectLine;
        const lineNumber = this.selectLine === `1` ? 0 : 1;
        if (this.endUser === null) {
            return;
        }
        this.oldCallerId = this.callerId;
        this.oldCallStatus = this.callStatus;
        this.endUser
            .changeLine(lineNumber)
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to change line`);
            console.error(error);
        });
    }
    changeReceiverVolume(volume) {
        const remoteAudio = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_2__["getAudio"])(`remoteAudio`);
        remoteAudio.volume = volume;
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // Message Panel Events
    onSendMessage(messageObj) {
        const extensionNum = messageObj.extension;
        const messageStr = messageObj.message;
        if (this.endUser === null) {
            return;
        }
        const target = `sip:${extensionNum}@${hostURL}`;
        this.endUser
            .message(target, messageStr)
            .catch((error) => {
            console.error(`[${this.endUser.id}] failed to send message`);
            console.error(error);
        });
    }
    onChangeSelExtension(extension) {
        this.selectedExtension = extension;
    }
    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    handleMeterLocal(stream) {
        this.localSoundMeter = new _utilities_sound_meter__WEBPACK_IMPORTED_MODULE_6__["LocalSoundMeter"](this.audioContext);
        this.localSoundMeter.connectToSource(stream, (e) => {
            this.micMeterRefresh = setInterval(() => {
                this.micLiveMeter = this.localSoundMeter.inputInstant;
            }, 1000 / 15);
        });
    }
    handleMeterRemote(stream) {
        this.remoteSoundMeter = new _utilities_sound_meter__WEBPACK_IMPORTED_MODULE_6__["RemoteSoundMeter"](this.audioContext);
        this.remoteSoundMeter.connectToSource(stream, (e) => {
            this.receiverMeterRefresh = setInterval(() => {
                this.receiverLiveMeter = this.remoteSoundMeter.calculateAudioLevels();
            }, 1000 / 15);
        });
    }
    handleMeterStop() {
        if (this.remoteSoundMeter !== undefined) {
            this.remoteSoundMeter.stop();
        }
        if (this.localSoundMeter !== undefined) {
            this.localSoundMeter.stop();
        }
        clearInterval(this.micMeterRefresh);
        clearInterval(this.receiverMeterRefresh);
        this.micLiveMeter = 100;
        this.receiverLiveMeter = 100;
    }
}
PhonePanelComponent.ɵfac = function PhonePanelComponent_Factory(t) { return new (t || PhonePanelComponent)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdirectiveInject"](_services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["PbxControlService"])); };
PhonePanelComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: PhonePanelComponent, selectors: [["app-phone-panel"]], decls: 24, vars: 25, consts: [[1, "container-fluid"], [1, "row", "phone-panel"], [1, "col-lg-3", "col-md-6", "col-sm-12"], [3, "callerId", "callStatus", "registerStatus", "register", "unregister"], [1, "col-lg-2", "col-md-6", "col-sm-12", "control-pad"], [3, "selectLine", "micMeter", "receiverMeter", "lineStatusOne", "lineStatusTwo", "changeReceiverVolume", "changeLine"], [1, "col-lg-4", "col-md-6", "col-sm-12", "control-pad"], [3, "holdBtnDisabled", "muteBtnDisabled", "dndBtnDisabled", "beginBtnDisabled", "endBtnDisabled", "dndStatus", "holdToggle", "muteToggle", "phoneContacts", "clickNumber", "changeNumber", "hold", "mute", "dnd", "hangupCall", "makeCall"], [1, "col-lg-3", "col-md-6", "col-sm-12", "control-pad"], [3, "transferState", "xferBtnDisabled", "monitorBtnDisabled", "messageBtnDisabled", "receivedMessages", "confState", "confBtnDisabled", "transfer", "monitor", "message", "conference"], [3, "messageContacts", "phoneContacts", "extensionsForReceived", "selectedExtension", "changeSelExtension", "sendMessage", 4, "ngIf"], ["id", "remoteAudio1", "controls", "", "hidden", "", 2, "margin-top", "50px"], ["id", "remoteAudio2", "controls", "", "hidden", "", 2, "margin-top", "50px"], ["id", "localAudio1", "controls", "", "hidden", "", 2, "margin-top", "50px"], ["id", "localAudio2", "controls", "", "hidden", "", 2, "margin-top", "50px"], [3, "messageContacts", "phoneContacts", "extensionsForReceived", "selectedExtension", "changeSelExtension", "sendMessage"]], template: function PhonePanelComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "app-user-info", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("register", function PhonePanelComponent_Template_app_user_info_register_3_listener($event) { return ctx.onRegister($event); })("unregister", function PhonePanelComponent_Template_app_user_info_unregister_3_listener() { return ctx.onUnregister(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "div", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "app-line-info", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("changeReceiverVolume", function PhonePanelComponent_Template_app_line_info_changeReceiverVolume_5_listener($event) { return ctx.changeReceiverVolume($event); })("changeLine", function PhonePanelComponent_Template_app_line_info_changeLine_5_listener($event) { return ctx.changeLine($event); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "div", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "app-phone-control", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("clickNumber", function PhonePanelComponent_Template_app_phone_control_clickNumber_7_listener($event) { return ctx.onClickNumber($event); })("changeNumber", function PhonePanelComponent_Template_app_phone_control_changeNumber_7_listener($event) { return ctx.onChangeNumber($event); })("hold", function PhonePanelComponent_Template_app_phone_control_hold_7_listener($event) { return ctx.onHold($event); })("mute", function PhonePanelComponent_Template_app_phone_control_mute_7_listener($event) { return ctx.onMute($event); })("dnd", function PhonePanelComponent_Template_app_phone_control_dnd_7_listener() { return ctx.onDnd(); })("hangupCall", function PhonePanelComponent_Template_app_phone_control_hangupCall_7_listener() { return ctx.onHangupCall(); })("makeCall", function PhonePanelComponent_Template_app_phone_control_makeCall_7_listener() { return ctx.onMakeCall(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](8, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](9, "app-misc-control", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("transfer", function PhonePanelComponent_Template_app_misc_control_transfer_9_listener($event) { return ctx.onMakeTransfer($event); })("monitor", function PhonePanelComponent_Template_app_misc_control_monitor_9_listener() { return ctx.onDialMonitor(); })("message", function PhonePanelComponent_Template_app_misc_control_message_9_listener() { return ctx.onMessageDialog(); })("conference", function PhonePanelComponent_Template_app_misc_control_conference_9_listener($event) { return ctx.onMakeConference($event); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "div");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](11, PhonePanelComponent_app_message_panel_11_Template, 1, 4, "app-message-panel", 10);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](12, "audio", 11);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](13, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](14, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](15, "audio", 12);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](16, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](17, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](18, "audio", 13);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](19, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](20, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](21, "audio", 14);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](22, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](23, "Your browser doesn't support HTML5 audio.");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("callerId", ctx.callerId)("callStatus", ctx.callStatus)("registerStatus", ctx.registerStatus);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("selectLine", ctx.selectLine)("micMeter", ctx.micLiveMeter)("receiverMeter", ctx.receiverLiveMeter)("lineStatusOne", ctx.lineStatusOne)("lineStatusTwo", ctx.lineStatusTwo);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("holdBtnDisabled", ctx.holdBtnDisabled)("muteBtnDisabled", ctx.muteBtnDisabled)("dndBtnDisabled", ctx.dndBtnDisabled)("beginBtnDisabled", ctx.beginBtnDisabled)("endBtnDisabled", ctx.endBtnDisabled)("dndStatus", ctx.dndStatus)("holdToggle", ctx.holdStatus)("muteToggle", ctx.muteStatus)("phoneContacts", ctx.phoneContacts);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("transferState", ctx.transferState)("xferBtnDisabled", ctx.xferBtnDisabled)("monitorBtnDisabled", ctx.monitorBtnDisabled)("messageBtnDisabled", ctx.messageBtnDisabled)("receivedMessages", ctx.receivedMessages)("confState", ctx.confState)("confBtnDisabled", ctx.confBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", ctx.isMessage);
    } }, directives: [_user_info_user_info_component__WEBPACK_IMPORTED_MODULE_7__["UserInfoComponent"], _line_info_line_info_component__WEBPACK_IMPORTED_MODULE_8__["LineInfoComponent"], _phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_9__["PhoneControlComponent"], _misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_10__["MiscControlComponent"], _angular_common__WEBPACK_IMPORTED_MODULE_11__["NgIf"], _message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_12__["MessagePanelComponent"]], styles: [".container-fluid[_ngcontent-%COMP%] {\n  padding: 3px;\n}\n\n.phone-panel[_ngcontent-%COMP%] {\n  display: flex;\n  align-items: center;\n  background-color: #1d1d1d;\n  border: 2px solid #c5c5c5;\n  border-bottom: 1px solid #1d1d1d;\n  margin: 0;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxwaG9uZS1wYW5lbC5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNFLFlBQUE7QUFDRjs7QUFFQTtFQUNFLGFBQUE7RUFDQSxtQkFBQTtFQUNBLHlCQUFBO0VBQ0EseUJBQUE7RUFDQSxnQ0FBQTtFQUNBLFNBQUE7QUFDRiIsImZpbGUiOiJwaG9uZS1wYW5lbC5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbIi5jb250YWluZXItZmx1aWQge1xyXG4gIHBhZGRpbmc6IDNweDtcclxufVxyXG5cclxuLnBob25lLXBhbmVsIHtcclxuICBkaXNwbGF5OiBmbGV4O1xyXG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgYmFja2dyb3VuZC1jb2xvcjogIzFkMWQxZDtcclxuICBib3JkZXI6IDJweCBzb2xpZCAjYzVjNWM1O1xyXG4gIGJvcmRlci1ib3R0b206IDFweCBzb2xpZCAjMWQxZDFkO1xyXG4gIG1hcmdpbjogMDtcclxufSJdfQ== */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](PhonePanelComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-phone-panel',
                templateUrl: './phone-panel.component.html',
                styleUrls: ['./phone-panel.component.scss']
            }]
    }], function () { return [{ type: _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_4__["PbxControlService"] }]; }, null); })();


/***/ }),

/***/ "CyWI":
/*!****************************************************!*\
  !*** ./src/app/actions/messagecontacts.actions.ts ***!
  \****************************************************/
/*! exports provided: ActionTypes, LoadMessageContactsBegin, LoadMessageContactsSuccess, LoadMessageContactsFailure, DeleteMessageContactBegin, DeleteMessageContactSuccess, DeleteMessageContactFailure, AddMessageContactBegin, AddMessageContactSuccess, AddMessageContactFailure */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "ActionTypes", function() { return ActionTypes; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadMessageContactsBegin", function() { return LoadMessageContactsBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadMessageContactsSuccess", function() { return LoadMessageContactsSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadMessageContactsFailure", function() { return LoadMessageContactsFailure; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "DeleteMessageContactBegin", function() { return DeleteMessageContactBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "DeleteMessageContactSuccess", function() { return DeleteMessageContactSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "DeleteMessageContactFailure", function() { return DeleteMessageContactFailure; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AddMessageContactBegin", function() { return AddMessageContactBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AddMessageContactSuccess", function() { return AddMessageContactSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AddMessageContactFailure", function() { return AddMessageContactFailure; });
var ActionTypes;
(function (ActionTypes) {
    ActionTypes["LoadMessageContactsBegin"] = "[MessageContacts] Load data begin";
    ActionTypes["LoadMessageContactsSuccess"] = "[MessageContacts] Load data success";
    ActionTypes["LoadMessageContactsFailure"] = "[MessageContacts] Load data failure";
    ActionTypes["DeleteMessageContactBegin"] = "[MessageContact] Delete data begin";
    ActionTypes["DeleteMessageContactSuccess"] = "[MessageContact] Delete data succuess";
    ActionTypes["DeleteMessageContactFailure"] = "[MessageContact] Delete data failure";
    ActionTypes["AddMessageContactBegin"] = "[MessageContact] Add data begin";
    ActionTypes["AddMessageContactSuccess"] = "[MessageContact] Add data succuess";
    ActionTypes["AddMessageContactFailure"] = "[MessageContact] Add data failure";
})(ActionTypes || (ActionTypes = {}));
class LoadMessageContactsBegin {
    constructor() {
        this.type = ActionTypes.LoadMessageContactsBegin;
    }
}
class LoadMessageContactsSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadMessageContactsSuccess;
    }
}
class LoadMessageContactsFailure {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadMessageContactsFailure;
    }
}
class DeleteMessageContactBegin {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.DeleteMessageContactBegin;
    }
}
class DeleteMessageContactSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.DeleteMessageContactSuccess;
    }
}
class DeleteMessageContactFailure {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.DeleteMessageContactFailure;
    }
}
class AddMessageContactBegin {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.AddMessageContactBegin;
    }
}
class AddMessageContactSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.AddMessageContactSuccess;
    }
}
class AddMessageContactFailure {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.AddMessageContactFailure;
    }
}


/***/ }),

/***/ "Fe7Y":
/*!*****************************************************!*\
  !*** ./src/app/reducers/messagecontacts.reducer.ts ***!
  \*****************************************************/
/*! exports provided: initialState, reducer, getMessageContacts */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "initialState", function() { return initialState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "reducer", function() { return reducer; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getMessageContacts", function() { return getMessageContacts; });
/* harmony import */ var _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./../actions/messagecontacts.actions */ "CyWI");

const initialState = {
    contacts: [],
    loading: false,
    error: null
};
function reducer(state = initialState, action) {
    switch (action.type) {
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadMessageContactsBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadMessageContactsSuccess: {
            return Object.assign(Object.assign({}, state), { loading: false, contacts: action.payload.contacts });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadMessageContactsFailure: {
            return Object.assign(Object.assign({}, state), { loading: false, error: action.payload.error });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].DeleteMessageContactBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].DeleteMessageContactSuccess: {
            let newContacts = Object.assign([], state.contacts);
            const hideContact = action.payload.contact;
            newContacts.forEach((item, index) => {
                if (item === hideContact.contact) {
                    newContacts.splice(index, 1);
                }
            });
            return Object.assign(Object.assign({}, state), { loading: false, contacts: newContacts });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].DeleteMessageContactFailure: {
            return Object.assign(Object.assign({}, state), { loading: false, contacts: action.payload.error });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].AddMessageContactBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].AddMessageContactSuccess: {
            let newContacts = Object.assign([], state.contacts);
            const addContact = action.payload.contact;
            newContacts.push(addContact.contact);
            return Object.assign(Object.assign({}, state), { loading: false, contacts: newContacts });
        }
        case _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].AddMessageContactFailure: {
            return Object.assign(Object.assign({}, state), { loading: false, contacts: action.payload.error });
        }
        default: {
            return state;
        }
    }
}
const getMessageContacts = (state) => state.contacts;


/***/ }),

/***/ "H+lm":
/*!***********************************************!*\
  !*** ./src/app/actions/phonestate.actions.ts ***!
  \***********************************************/
/*! exports provided: ActionTypes, LoadPhoneStateBegin, LoadPhoneStateSuccess, LoadPhoneStateFailure */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "ActionTypes", function() { return ActionTypes; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneStateBegin", function() { return LoadPhoneStateBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneStateSuccess", function() { return LoadPhoneStateSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneStateFailure", function() { return LoadPhoneStateFailure; });
var ActionTypes;
(function (ActionTypes) {
    ActionTypes["LoadPhoneStateBegin"] = "[PhoneState] Load data begin";
    ActionTypes["LoadPhoneStateSuccess"] = "[PhoneState] Load data success";
    ActionTypes["LoadPhoneStateFailer"] = "[PhoneState] Load data failure";
})(ActionTypes || (ActionTypes = {}));
class LoadPhoneStateBegin {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneStateBegin;
    }
}
class LoadPhoneStateSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneStateSuccess;
    }
}
class LoadPhoneStateFailure {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneStateFailer;
    }
}


/***/ }),

/***/ "IGZg":
/*!***********************************!*\
  !*** ./src/app/reducers/index.ts ***!
  \***********************************/
/*! exports provided: reducers, metaReducers, getPhoneUserState, getPhoneContactsState, getMessageHistoriesState, getMessageContactsState, getPhoneStateState */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "reducers", function() { return reducers; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "metaReducers", function() { return metaReducers; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getPhoneUserState", function() { return getPhoneUserState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getPhoneContactsState", function() { return getPhoneContactsState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getMessageHistoriesState", function() { return getMessageHistoriesState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getMessageContactsState", function() { return getMessageContactsState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getPhoneStateState", function() { return getPhoneStateState; });
/* harmony import */ var _environments_environment__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../../environments/environment */ "AytR");
/* harmony import */ var _phoneuser_reducer__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./phoneuser.reducer */ "V4iC");
/* harmony import */ var _phonecontacts_reducer__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./phonecontacts.reducer */ "3OFG");
/* harmony import */ var _messagehistories_reducer__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ./messagehistories.reducer */ "MxLQ");
/* harmony import */ var _messagecontacts_reducer__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ./messagecontacts.reducer */ "Fe7Y");
/* harmony import */ var _phonestate_reducer__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ./phonestate.reducer */ "nR2K");






const reducers = {
    phoneuser: _phoneuser_reducer__WEBPACK_IMPORTED_MODULE_1__["reducer"],
    phonecontacts: _phonecontacts_reducer__WEBPACK_IMPORTED_MODULE_2__["reducer"],
    messagehistories: _messagehistories_reducer__WEBPACK_IMPORTED_MODULE_3__["reducer"],
    messagecontacts: _messagecontacts_reducer__WEBPACK_IMPORTED_MODULE_4__["reducer"],
    phonestate: _phonestate_reducer__WEBPACK_IMPORTED_MODULE_5__["reducer"],
};
const metaReducers = !_environments_environment__WEBPACK_IMPORTED_MODULE_0__["environment"].production ? [] : [];
const getPhoneUserState = (state) => state.phoneuser;
const getPhoneContactsState = (state) => state.phonecontacts;
const getMessageHistoriesState = (state) => state.messagehistories;
const getMessageContactsState = (state) => state.messagecontacts;
const getPhoneStateState = (state) => state.phonestate;


/***/ }),

/***/ "MsfZ":
/*!*************************************!*\
  !*** ./src/app/models/phoneuser.ts ***!
  \*************************************/
/*! exports provided: PhoneUser */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PhoneUser", function() { return PhoneUser; });
class PhoneUser {
}


/***/ }),

/***/ "MxLQ":
/*!******************************************************!*\
  !*** ./src/app/reducers/messagehistories.reducer.ts ***!
  \******************************************************/
/*! exports provided: initialState, reducer, getMessageHistories */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "initialState", function() { return initialState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "reducer", function() { return reducer; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getMessageHistories", function() { return getMessageHistories; });
/* harmony import */ var _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./../actions/messagehistories.actions */ "0ZPA");

const initialState = {
    histories: [],
    loading: false,
    error: null
};
function reducer(state = initialState, action) {
    switch (action.type) {
        case _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadMessageHistoriesBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadMessageHistoriesSuccess: {
            return Object.assign(Object.assign({}, state), { loading: false, histories: action.payload.histories });
        }
        case _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadMessageHistoriesFailure: {
            return Object.assign(Object.assign({}, state), { loading: false, error: action.payload.error });
        }
        case _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].UpdateMessageHistories: {
            return Object.assign(Object.assign({}, state), { loading: false, histories: action.payload.histories, error: null });
        }
        case _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].AddMessageHistory: {
            let newHistories = Object.assign([], state.histories);
            newHistories.push(action.payload.history);
            return Object.assign(Object.assign({}, state), { loading: false, histories: newHistories, error: null });
        }
        default: {
            return state;
        }
    }
}
const getMessageHistories = (state) => state.histories;


/***/ }),

/***/ "OEVN":
/*!******************************************!*\
  !*** ./src/app/utilities/parse-utils.ts ***!
  \******************************************/
/*! exports provided: parseContact, parseState, parseDnd, parseWebRtcDemo, parseMessageHistories, parseMessageContact */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "parseContact", function() { return parseContact; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "parseState", function() { return parseState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "parseDnd", function() { return parseDnd; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "parseWebRtcDemo", function() { return parseWebRtcDemo; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "parseMessageHistories", function() { return parseMessageHistories; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "parseMessageContact", function() { return parseMessageContact; });
/* harmony import */ var xml2js__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! xml2js */ "CDzl");
/* harmony import */ var xml2js__WEBPACK_IMPORTED_MODULE_0___default = /*#__PURE__*/__webpack_require__.n(xml2js__WEBPACK_IMPORTED_MODULE_0__);
/* harmony import */ var _models_phonestate__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../models/phonestate */ "sJeX");
/* harmony import */ var _models_phoneuser__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../models/phoneuser */ "MsfZ");



function parseContact(data) {
    const arr = [];
    const parser = new xml2js__WEBPACK_IMPORTED_MODULE_0__["Parser"]({
        trim: true,
        explicitArray: true
    });
    parser.parseString(data, (err, result) => {
        const envelope = result['s:Envelope'];
        const body = envelope['s:Body'];
        const dirRes = body[0].User_GetDirectoryResponse;
        const dirResult = dirRes[0].User_GetDirectoryResult;
        const aPbxUserList = dirResult[0]['a:PbxUserLite'];
        for (const k in aPbxUserList) {
            const item = aPbxUserList[k];
            arr.push({
                extension: item['a:Extension'][0],
                firstName: item['a:FirstName'][0],
                lastName: item['a:LastName'][0],
                state: item['a:State'][0]
            });
        }
    });
    return arr;
}
function parseState(data) {
    let phoneState = new _models_phonestate__WEBPACK_IMPORTED_MODULE_1__["PhoneState"];
    const parser = new xml2js__WEBPACK_IMPORTED_MODULE_0__["Parser"]({
        time: true,
        explicitArray: true
    });
    parser.parseString(data, (err, result) => {
        const envelope = result['s:Envelope'];
        const body = envelope['s:Body'];
        const response = body[0].User_GetStateResponse;
        const res = response[0].User_GetStateResult;
        const stateData = res[0];
        phoneState.extension = stateData['a:Extension'][0];
        phoneState.firstName = stateData['a:FirstName'][0];
        phoneState.lastName = stateData['a:LastName'][0];
        phoneState.state = stateData['a:State'][0];
    });
    return phoneState;
}
function parseDnd(data) {
    let dndResult;
    const parser = new xml2js__WEBPACK_IMPORTED_MODULE_0__["Parser"]({
        trim: true,
        explicitArray: true
    });
    parser.parseString(data, (err, result) => {
        const envelope = result['s:Envelope'];
        const body = envelope['s:Body'];
        const dndRes = body[0].ToggleDndResponse;
        dndResult = dndRes[0].ToggleDndResult;
    });
    return dndResult[0];
}
function parseWebRtcDemo(data) {
    let phoneUser = new _models_phoneuser__WEBPACK_IMPORTED_MODULE_2__["PhoneUser"];
    const parser = new xml2js__WEBPACK_IMPORTED_MODULE_0__["Parser"]({
        trim: true,
        explicitArray: true
    });
    parser.parseString(data, (err, result) => {
        const envelope = result['s:Envelope'];
        const body = envelope['s:Body'];
        const response = body[0].WebRtcDemoResponse;
        const res = response[0].WebRtcDemoResult;
        const userData = res[0];
        phoneUser.authName = userData['a:authName'][0];
        phoneUser.authPassword = userData['a:authPassword'][0];
        phoneUser.clientId = userData['a:clientId'][0];
        phoneUser.displayName = userData['a:displayName'][0];
        phoneUser.extenNumber = userData['a:extenNumber'][0];
    });
    return phoneUser;
}
function parseMessageHistories(data) {
    const histories = [];
    const parser = new xml2js__WEBPACK_IMPORTED_MODULE_0__["Parser"]({
        trim: true,
        explicitArray: true
    });
    parser.parseString(data, (err, result) => {
        const envelope = result['s:Envelope'];
        const body = envelope['s:Body'];
        const dirRes = body[0].Message_GetMessagesResponse;
        const dirResult = dirRes[0].Message_GetMessagesResult;
        const aMessageList = dirResult[0]['a:SipMessage'] !== undefined ? dirResult[0]['a:SipMessage'] : [];
        for (const k in aMessageList) {
            const item = aMessageList[k];
            const datetime = new Date(item['a:Entrydate'][0]);
            datetime.setTime(datetime.getTime() - 60000 * (datetime.getTimezoneOffset()));
            histories.push({
                body: item['a:Body'][0],
                datetime: datetime,
                messageId: item['a:messageid'][0],
                sent: item['a:sent'][0] === 'true'
            });
        }
    });
    return histories;
}
function parseMessageContact(data) {
    const arr = [];
    const parser = new xml2js__WEBPACK_IMPORTED_MODULE_0__["Parser"]({
        trim: true,
        explicitArray: true
    });
    parser.parseString(data, (err, result) => {
        const envelope = result['s:Envelope'];
        const body = envelope['s:Body'];
        const dirRes = body[0].Message_GetActiveConversationsResponse;
        const dirResult = dirRes[0].Message_GetActiveConversationsResult;
        const aPbxUserList = dirResult[0]['a:PbxUserLite'];
        for (const k in aPbxUserList) {
            const item = aPbxUserList[k];
            arr.push({
                extension: item['a:Extension'][0],
                firstName: item['a:FirstName'][0],
                lastName: item['a:LastName'][0]
            });
        }
    });
    return arr;
}


/***/ }),

/***/ "QBJJ":
/*!*******************************************************************!*\
  !*** ./src/app/components/misc-control/misc-control.component.ts ***!
  \*******************************************************************/
/*! exports provided: MiscControlComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "MiscControlComponent", function() { return MiscControlComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../utilities/ui-utils */ "vQMo");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/common */ "ofXK");




function MiscControlComponent_div_12_Template(rf, ctx) { if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 6);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "span");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx_r0.receivedMessages);
} }
class MiscControlComponent {
    constructor() {
        this.transfer = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.monitor = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.message = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.conference = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
    }
    ngOnInit() { }
    onMakeTransfer() {
        let completed = false;
        const btnText = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getButtonText"])('transfer-call').toLowerCase();
        if (btnText === `x-fer`) {
            completed = false;
        }
        else if (btnText === `complete x-fer`) {
            completed = true;
        }
        this.transfer.emit(completed);
    }
    onDialMonitor() {
        this.monitor.emit();
    }
    onMessage() {
        this.message.emit();
    }
    onMakeConference() {
        let completed = false;
        const btnText = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getButtonText"])(`conf-call`).toLowerCase();
        if (btnText === `conference`) {
            completed = false;
        }
        else if (btnText === `complete conf`) {
            completed = true;
        }
        this.conference.emit(completed);
    }
}
MiscControlComponent.ɵfac = function MiscControlComponent_Factory(t) { return new (t || MiscControlComponent)(); };
MiscControlComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: MiscControlComponent, selectors: [["app-misc-control"]], inputs: { xferBtnDisabled: "xferBtnDisabled", transferState: "transferState", monitorBtnDisabled: "monitorBtnDisabled", messageBtnDisabled: "messageBtnDisabled", receivedMessages: "receivedMessages", confBtnDisabled: "confBtnDisabled", confState: "confState" }, outputs: { transfer: "transfer", monitor: "monitor", message: "message", conference: "conference" }, decls: 13, vars: 7, consts: [[1, "row"], [1, "btns-panel"], ["id", "transfer-call", 1, "btn", "btn-fill", "btn-normal", "phone-ctrlbtn", 3, "disabled", "click"], [1, "btn", "btn-fill", "btn-normal", "phone-ctrlbtn", 3, "disabled", "click"], ["id", "conf-call", 1, "btn", "btn-fill", "btn-normal", "phone-ctrlbtn", 3, "disabled", "click"], ["class", " received-number", 4, "ngIf"], [1, "received-number"]], template: function MiscControlComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "button", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MiscControlComponent_Template_button_click_2_listener() { return ctx.onMakeTransfer(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "button", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MiscControlComponent_Template_button_click_4_listener() { return ctx.onDialMonitor(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](5, "Monitor");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](8, "button", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MiscControlComponent_Template_button_click_8_listener() { return ctx.onMessage(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](9, "Message");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "button", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MiscControlComponent_Template_button_click_10_listener() { return ctx.onMakeConference(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](11);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](12, MiscControlComponent_div_12_Template, 3, 1, "div", 5);
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.xferBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.transferState ? "Complete X-fer" : "X-fer");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.monitorBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.messageBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("disabled", ctx.confBtnDisabled);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.confState ? "Complete Conf" : "Conference");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", ctx.receivedMessages > 0);
    } }, directives: [_angular_common__WEBPACK_IMPORTED_MODULE_2__["NgIf"]], styles: [".phone-ctrlbtn[_ngcontent-%COMP%] {\n  width: 80px;\n}\n\n.btns-panel[_ngcontent-%COMP%] {\n  position: relative;\n}\n\n.received-number[_ngcontent-%COMP%] {\n  position: absolute;\n  border-radius: 50%;\n  width: 20px;\n  height: 20px;\n  background-color: #FF0000;\n  color: white;\n  font-weight: 900;\n  right: 100px;\n  top: 0px;\n  padding: 2px 6px;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxtaXNjLWNvbnRyb2wuY29tcG9uZW50LnNjc3MiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDRSxXQUFBO0FBQ0Y7O0FBRUE7RUFDRSxrQkFBQTtBQUNGOztBQUVBO0VBQ0Usa0JBQUE7RUFDQSxrQkFBQTtFQUNBLFdBQUE7RUFDQSxZQUFBO0VBQ0EseUJBQUE7RUFDQSxZQUFBO0VBQ0EsZ0JBQUE7RUFDQSxZQUFBO0VBQ0EsUUFBQTtFQUNBLGdCQUFBO0FBQ0YiLCJmaWxlIjoibWlzYy1jb250cm9sLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiLnBob25lLWN0cmxidG4ge1xyXG4gIHdpZHRoOiA4MHB4O1xyXG59XHJcblxyXG4uYnRucy1wYW5lbCB7XHJcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG59XHJcblxyXG4ucmVjZWl2ZWQtbnVtYmVyIHtcclxuICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgYm9yZGVyLXJhZGl1czogNTAlO1xyXG4gIHdpZHRoOiAyMHB4O1xyXG4gIGhlaWdodDogMjBweDtcclxuICBiYWNrZ3JvdW5kLWNvbG9yOiAjRkYwMDAwO1xyXG4gIGNvbG9yOiB3aGl0ZTtcclxuICBmb250LXdlaWdodDogOTAwO1xyXG4gIHJpZ2h0OiAxMDBweDtcclxuICB0b3A6IDBweDtcclxuICBwYWRkaW5nOiAycHggNnB4O1xyXG59Il19 */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](MiscControlComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-misc-control',
                templateUrl: './misc-control.component.html',
                styleUrls: ['./misc-control.component.scss']
            }]
    }], function () { return []; }, { transfer: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], monitor: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], message: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], conference: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], xferBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], transferState: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], monitorBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], messageBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], receivedMessages: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], confBtnDisabled: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], confState: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }] }); })();


/***/ }),

/***/ "Sy1n":
/*!**********************************!*\
  !*** ./src/app/app.component.ts ***!
  \**********************************/
/*! exports provided: AppComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AppComponent", function() { return AppComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _components_popup_phone_popup_phone_component__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./components/popup-phone/popup-phone.component */ "5iaO");
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/router */ "tyNb");




class AppComponent {
    constructor() {
        this.title = 'phone-endpoint';
    }
}
AppComponent.ɵfac = function AppComponent_Factory(t) { return new (t || AppComponent)(); };
AppComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: AppComponent, selectors: [["app-root"]], decls: 4, vars: 0, consts: [[1, "wrapper"], [1, "main-panel"]], template: function AppComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](2, "app-popup-phone");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](3, "router-outlet");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } }, directives: [_components_popup_phone_popup_phone_component__WEBPACK_IMPORTED_MODULE_1__["PopupPhoneComponent"], _angular_router__WEBPACK_IMPORTED_MODULE_2__["RouterOutlet"]], styles: ["\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IiIsImZpbGUiOiJhcHAuY29tcG9uZW50LnNjc3MifQ== */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](AppComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-root',
                templateUrl: './app.component.html',
                styleUrls: ['./app.component.scss']
            }]
    }], null, null); })();


/***/ }),

/***/ "T66i":
/*!*********************************************************************!*\
  !*** ./src/app/components/message-panel/message-panel.component.ts ***!
  \*********************************************************************/
/*! exports provided: MessagePanelComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "MessagePanelComponent", function() { return MessagePanelComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../utilities/ui-utils */ "vQMo");
/* harmony import */ var _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../../services/pbxcontrol.service */ "mH+t");
/* harmony import */ var _angular_forms__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/forms */ "3Pt+");
/* harmony import */ var _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @angular/material/icon */ "NFeN");
/* harmony import */ var _angular_material_button__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @angular/material/button */ "bTqV");
/* harmony import */ var _angular_material_form_field__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! @angular/material/form-field */ "kmnG");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! @angular/common */ "ofXK");
/* harmony import */ var ng_click_outside__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ng-click-outside */ "Hicy");
/* harmony import */ var _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! @angular/material/menu */ "STbY");











const _c0 = ["scrollMe"];
const _c1 = ["messages"];
function MessagePanelComponent_div_12_div_2_Template(rf, ctx) { if (rf & 1) {
    const _r7 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 23);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MessagePanelComponent_div_12_div_2_Template_div_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r7); const item_r5 = ctx.$implicit; const ctx_r6 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](2); return ctx_r6.clickSearchList(item_r5.extension); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 24);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "p");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "div", 25);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "p", 26);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](6);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const item_r5 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate2"]("", item_r5.firstName, " ", item_r5.lastName, "");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", item_r5.state);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](item_r5.extension);
} }
function MessagePanelComponent_div_12_Template(rf, ctx) { if (rf & 1) {
    const _r9 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 20);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 21);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("clickOutside", function MessagePanelComponent_div_12_Template_div_clickOutside_1_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r9); const ctx_r8 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r8.onClickOutsideSearch($event); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](2, MessagePanelComponent_div_12_div_2_Template, 7, 4, "div", 22);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", ctx_r0.searchResult);
} }
function MessagePanelComponent_div_15_div_8_Template(rf, ctx) { if (rf & 1) {
    const _r15 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 31);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "button", 32);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "mat-icon");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3, "more_vert");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "mat-menu", 33, 34);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "button", 35);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MessagePanelComponent_div_15_div_8_Template_button_click_6_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r15); const contact_r10 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]().$implicit; const ctx_r13 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r13.onHideContact(contact_r10.extension); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "span");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](8, "Hide");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const _r12 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵreference"](5);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("matMenuTriggerFor", _r12);
} }
const _c2 = function (a2) { return { "row": true, "contact-item": true, "received": a2 }; };
const _c3 = function (a2) { return { "col": true, "contact-content": true, "selected": a2 }; };
function MessagePanelComponent_div_15_Template(rf, ctx) { if (rf & 1) {
    const _r17 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 27);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MessagePanelComponent_div_15_Template_div_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r17); const contact_r10 = ctx.$implicit; const ctx_r16 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r16.onSelectContact(contact_r10.extension); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 26);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div", 28);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "p");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](4);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "div", 29);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "p");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](7);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](8, MessagePanelComponent_div_15_div_8_Template, 9, 1, "div", 30);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const contact_r10 = ctx.$implicit;
    const ctx_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction1"](7, _c2, ctx_r1.extensionsForReceived.indexOf(contact_r10.extension) > -1))("id", contact_r10.extension);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction1"](9, _c3, contact_r10.extension === ctx_r1.selectedExtension));
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate2"]("", contact_r10.firstName, " ", contact_r10.lastName, "");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](contact_r10.extension);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", contact_r10.extension === ctx_r1.selectedExtension);
} }
const _c4 = function (a1) { return { "row": true, "received": a1, "mb-3": true }; };
const _c5 = function (a0, a1) { return { "received-message": a0, "sent-message": a1 }; };
function MessagePanelComponent_div_24_div_5_Template(rf, ctx) { if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 26, 38);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "span", 39);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](4);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpipe"](5, "date");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "span", 26);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](7);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const history_r20 = ctx.$implicit;
    const ctx_r19 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction1"](8, _c4, !history_r20.sent));
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](4);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate2"](" ", history_r20.sent ? "" : ctx_r19.curName + ", ", "", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpipeBind2"](5, 5, history_r20.datetime, "h:mm a"), " ");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction2"](10, _c5, !history_r20.sent, history_r20.sent));
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate1"](" ", history_r20.body, " ");
} }
function MessagePanelComponent_div_24_Template(rf, ctx) { if (rf & 1) {
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 36);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "span");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpipe"](4, "date");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](5, MessagePanelComponent_div_24_div_5_Template, 8, 13, "div", 37);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const group_r18 = ctx.$implicit;
    const ctx_r3 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate1"](" ", group_r18.actualDay.toString() === ctx_r3.todayDate.toString() ? "Today" : _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpipeBind2"](4, 2, group_r18.actualDay, "EEEE, MMMM d, yyyy"), " ");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", group_r18.messages);
} }
class MessagePanelComponent {
    constructor(pbxControlService) {
        this.pbxControlService = pbxControlService;
        this.searchResult = [];
        this.messageHistories = [];
        this.selectedExtension = undefined;
        this.groupedMessages = [];
        this.todayDate = null;
        this.sendMessage = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.changeSelExtension = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.hidePanel = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.scrollToBottom = () => {
            try {
                this.scrollMe.nativeElement.scrollTop = this.scrollMe.nativeElement.scrollHeight;
            }
            catch (err) { }
        };
    }
    ngOnInit() {
        const today = new Date();
        this.todayDate = new Date(today.getTime() - (today.getTime() % 86400000) + today.getTimezoneOffset() * 60000);
    }
    ngAfterViewInit() {
        this.getMessageHistories();
        this.scrollToBottom();
        this.messages.changes.subscribe(this.scrollToBottom);
    }
    getMessageHistories() {
        if (this.selectedExtension) {
            this.pbxControlService.loadMessageHistories(this.selectedExtension);
            this.pbxControlService.getMessageHistories().subscribe(historiesState => {
                this.messageHistories = historiesState.histories;
                this.groupedMessages = this.groupByDate(this.messageHistories);
            });
            const activeContact = this.phoneContacts.find(e => e.extension === this.selectedExtension);
            if (activeContact === undefined) {
                this.curName = ``;
            }
            else {
                this.curName = activeContact.firstName + ` ` + activeContact.lastName;
            }
        }
    }
    groupByDate(messages) {
        const grouped = [];
        messages.forEach((msg, index) => {
            const actualDay = new Date(msg.datetime.getTime() - (msg.datetime.getTime() % 86400000) + msg.datetime.getTimezoneOffset() * 60000);
            let group = grouped.find(e => e.actualDay.toString() === actualDay.toString());
            const messages = [];
            messages.push(msg);
            if (group === undefined) {
                grouped.push({
                    actualDay: actualDay,
                    messages: messages
                });
            }
            else {
                group.messages.push(msg);
            }
        });
        return grouped;
    }
    onSelectContact(extension) {
        this.messageHistories = [];
        this.selectedExtension = extension;
        this.getMessageHistories();
        this.extensionsForReceived.forEach((item, index) => {
            if (item === this.selectedExtension) {
                this.extensionsForReceived.splice(index, 1);
            }
        });
        this.changeSelExtension.emit(extension);
    }
    onHideContact(extension) {
        this.selectedExtension = extension;
        const hideContact = this.messageContacts.find(e => e.extension === this.selectedExtension);
        this.pbxControlService.deleteMessageContact(hideContact);
        this.pbxControlService.updateMessageHistories([]);
        this.selectedExtension = undefined;
        this.curName = undefined;
    }
    onSendMessage() {
        const messageStr = this.messageStr;
        this.messageStr = ``;
        if (this.selectedExtension === undefined || messageStr === ``) {
            return;
        }
        this.sendMessage.emit({ extension: this.selectedExtension, message: messageStr });
        const newMessage = {
            body: messageStr,
            datetime: new Date(),
            messageId: 0,
            sent: true
        };
        this.pbxControlService.addMessageHistory(newMessage);
    }
    onHidePanel() {
        this.hidePanel.emit();
    }
    searchContact() {
        const searchWord = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getInputValue"])(`search-text`);
        if (searchWord) {
            this.searchResult = this.phoneContacts.filter((ele, i, array) => {
                const eleStr = ele.extension + ele.firstName + ele.lastName;
                const arrayelement = eleStr.toLowerCase();
                return arrayelement.includes(searchWord);
            });
        }
        else {
            this.searchResult = [];
        }
    }
    onClickOutsideSearch(e) {
        this.searchResult = [];
    }
    clickSearchList(extension) {
        if (extension) {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["setInputValue"])(`search-text`, extension);
        }
        else {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["setInputValue"])(`search-text`, ``);
        }
        this.searchResult = [];
    }
    onAddContact() {
        const extension = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getInputValue"])(`search-text`);
        if (this.messageContacts.findIndex(e => e.extension === extension) === -1) {
            const phoneContact = this.phoneContacts.find(e => e.extension === extension);
            const addContact = {
                extension: phoneContact.extension,
                firstName: phoneContact.firstName,
                lastName: phoneContact.lastName
            };
            this.pbxControlService.addMessageContact(addContact);
        }
        this.selectedExtension = extension;
        this.getMessageHistories();
    }
}
MessagePanelComponent.ɵfac = function MessagePanelComponent_Factory(t) { return new (t || MessagePanelComponent)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdirectiveInject"](_services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_2__["PbxControlService"])); };
MessagePanelComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: MessagePanelComponent, selectors: [["app-message-panel"]], viewQuery: function MessagePanelComponent_Query(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵviewQuery"](_c0, true);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵviewQuery"](_c1, true);
    } if (rf & 2) {
        let _t;
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵqueryRefresh"](_t = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵloadQuery"]()) && (ctx.scrollMe = _t.first);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵqueryRefresh"](_t = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵloadQuery"]()) && (ctx.messages = _t);
    } }, inputs: { curName: "curName", extensionsForReceived: "extensionsForReceived", messageContacts: "messageContacts", phoneContacts: "phoneContacts" }, outputs: { sendMessage: "sendMessage", changeSelExtension: "changeSelExtension", hidePanel: "hidePanel" }, decls: 32, vars: 5, consts: [[1, "col-lg-6", "col-md-12", "col-sm-12", "message-panel"], [1, "row"], [1, "col-4", "contact-list"], [1, "row", "search-pad"], [1, "col"], ["autocomplete", "off", 1, "form-inline", "search-form"], ["type", "text", "placeholder", "Find people and conversations.", "id", "search-text", 1, "form-control", 3, "input"], [1, "row", "plus-pad"], ["mat-button", "", "matSuffix", "", "mat-icon-button", "", 1, "plus-btn", 3, "click"], ["class", " row search-result-pad", 4, "ngIf"], [1, "row", "contacts-pad"], [3, "ngClass", "id", "click", 4, "ngFor", "ngForOf"], [1, "col-8", "message-list"], [1, "col", "current-name"], ["id", "message-box", 1, "col", "message-box"], ["scrollMe", ""], [4, "ngFor", "ngForOf"], [1, "form-inline", "message-form"], ["type", "text", "placeholder", "Type Message", "name", "message", 1, "form-control", 3, "ngModel", "ngModelChange"], ["mat-button", "", "matSuffix", "", "mat-icon-button", "", "aria-label", "Clear", 3, "click"], [1, "row", "search-result-pad"], [1, "col", "search-result-list", 3, "clickOutside"], ["class", " row", 3, "click", 4, "ngFor", "ngForOf"], [1, "row", 3, "click"], [1, "col-8"], [1, "col-4"], [3, "ngClass"], [3, "ngClass", "id", "click"], [1, "row", "contact-name"], [1, "row", "contact-number"], ["class", " contact-menu", 4, "ngIf"], [1, "contact-menu"], ["mat-icon-button", "", "aria-label", "Example icon-button with a menu", 3, "matMenuTriggerFor"], ["xPosition", "before", "yPosition", "below"], ["menu", "matMenu"], ["mat-menu-item", "", 3, "click"], [1, "date-info"], [3, "ngClass", 4, "ngFor", "ngForOf"], ["messages", ""], [1, "time-info"]], template: function MessagePanelComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "div", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "div", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "form", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "mat-icon");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](7, "search");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](8, "input", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("input", function MessagePanelComponent_Template_input_input_8_listener() { return ctx.searchContact(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](9, "div", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "button", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MessagePanelComponent_Template_button_click_10_listener() { return ctx.onAddContact(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](11, "+");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](12, MessagePanelComponent_div_12_Template, 3, 1, "div", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](13, "div", 10);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](14, "div", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](15, MessagePanelComponent_div_15_Template, 9, 11, "div", 11);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](16, "div", 12);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](17, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](18, "div", 13);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](19, "p");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](20);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](21, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](22, "div", 14, 15);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](24, MessagePanelComponent_div_24_Template, 6, 5, "div", 16);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](25, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](26, "div", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](27, "form", 17);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](28, "input", 18);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("ngModelChange", function MessagePanelComponent_Template_input_ngModelChange_28_listener($event) { return ctx.messageStr = $event; });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](29, "button", 19);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function MessagePanelComponent_Template_button_click_29_listener() { return ctx.onSendMessage(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](30, "mat-icon");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](31, "send");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](12);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", ctx.searchResult.length > 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", ctx.messageContacts);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.curName);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", ctx.groupedMessages);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngModel", ctx.messageStr);
    } }, directives: [_angular_forms__WEBPACK_IMPORTED_MODULE_3__["ɵangular_packages_forms_forms_y"], _angular_forms__WEBPACK_IMPORTED_MODULE_3__["NgControlStatusGroup"], _angular_forms__WEBPACK_IMPORTED_MODULE_3__["NgForm"], _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIcon"], _angular_material_button__WEBPACK_IMPORTED_MODULE_5__["MatButton"], _angular_material_form_field__WEBPACK_IMPORTED_MODULE_6__["MatSuffix"], _angular_common__WEBPACK_IMPORTED_MODULE_7__["NgIf"], _angular_common__WEBPACK_IMPORTED_MODULE_7__["NgForOf"], _angular_forms__WEBPACK_IMPORTED_MODULE_3__["DefaultValueAccessor"], _angular_forms__WEBPACK_IMPORTED_MODULE_3__["NgControlStatus"], _angular_forms__WEBPACK_IMPORTED_MODULE_3__["NgModel"], ng_click_outside__WEBPACK_IMPORTED_MODULE_8__["ClickOutsideDirective"], _angular_common__WEBPACK_IMPORTED_MODULE_7__["NgClass"], _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuTrigger"], _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenu"], _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuItem"]], pipes: [_angular_common__WEBPACK_IMPORTED_MODULE_7__["DatePipe"]], styles: ["button[_ngcontent-%COMP%]:focus {\n  outline: none;\n}\n\n.message-panel[_ngcontent-%COMP%] {\n  position: fixed;\n  width: 620px;\n  height: 468px;\n  top: 3px;\n  left: 317px;\n  background-color: #1d1d1d;\n  border: 2px solid #c5c5c5;\n  padding: 5px 5px;\n}\n\n.message-panel[_ngcontent-%COMP%]   .col[_ngcontent-%COMP%] {\n  padding-left: 5px;\n  padding-right: 5px;\n}\n\n.contact-list[_ngcontent-%COMP%] {\n  border-right: 2px solid #75757a;\n  padding: 5px 5px;\n  overflow-y: auto;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-pad[_ngcontent-%COMP%] {\n  margin-bottom: 30px;\n  color: #ffffff;\n  position: relative;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-pad[_ngcontent-%COMP%]   .search-form[_ngcontent-%COMP%] {\n  background-color: #2f2f33;\n  border-radius: 7px;\n  padding: 2px 4px;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-pad[_ngcontent-%COMP%]   .search-form[_ngcontent-%COMP%]   input[_ngcontent-%COMP%] {\n  border: none;\n  width: calc(100% - 24px);\n}\n\n.contact-list[_ngcontent-%COMP%]   .plus-pad[_ngcontent-%COMP%] {\n  position: absolute;\n  top: 30px;\n  right: 25px;\n}\n\n.contact-list[_ngcontent-%COMP%]   .plus-pad[_ngcontent-%COMP%]   .plus-btn[_ngcontent-%COMP%] {\n  font-size: 20px;\n  background-color: #06002f;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%] {\n  margin: 0px 0px;\n  position: absolute;\n  z-index: 9999;\n  top: 60px;\n  left: 50px;\n  background-color: transparent;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%] {\n  padding: 8px 20px;\n  background-color: #1d1d1d;\n  border: 2px solid #75757a;\n  border-top: none;\n  width: 170px;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   .col-4[_ngcontent-%COMP%] {\n  padding: 0px 5px;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   p[_ngcontent-%COMP%] {\n  text-align: left;\n  color: #ffffff;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   p.Offline[_ngcontent-%COMP%] {\n  border-right: 4px solid grey;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   p.Idle[_ngcontent-%COMP%] {\n  border-right: 4px solid blue;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   p.Talk[_ngcontent-%COMP%] {\n  border-right: 4px solid green;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   p.Wrap[_ngcontent-%COMP%] {\n  border-right: 4px solid yellow;\n}\n\n.contact-list[_ngcontent-%COMP%]   .search-result-pad[_ngcontent-%COMP%]   .search-result-list[_ngcontent-%COMP%]   p.Dnd[_ngcontent-%COMP%] {\n  border-right: 4px solid red;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .contact-item[_ngcontent-%COMP%] {\n  margin-top: 10px;\n  margin-bottom: 10px;\n  position: relative;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .contact-content[_ngcontent-%COMP%] {\n  padding: 5px 25px;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .selected[_ngcontent-%COMP%] {\n  background-color: #2f2f33;\n  border-radius: 8px;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .received[_ngcontent-%COMP%] {\n  border-left: 4px solid #67e370;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .contact-name[_ngcontent-%COMP%] {\n  justify-content: start;\n  font-size: 0.8rem;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .contact-number[_ngcontent-%COMP%] {\n  justify-content: start;\n  font-size: 0.5rem;\n}\n\n.contact-list[_ngcontent-%COMP%]   .contacts-pad[_ngcontent-%COMP%]   .contact-menu[_ngcontent-%COMP%] {\n  position: absolute;\n  right: 0px;\n  top: 4px;\n  color: #ffffff;\n}\n\n.message-list[_ngcontent-%COMP%] {\n  padding: 5px 5px;\n}\n\n.message-list[_ngcontent-%COMP%]   .current-name[_ngcontent-%COMP%] {\n  padding: 10px 10px 15px 10px;\n  border-bottom: 2px solid #75757a;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%] {\n  height: 340px;\n  padding: 10px 5px;\n  border-bottom: 2px solid #75757a;\n  overflow-y: auto;\n  color: #ffffff;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .row[_ngcontent-%COMP%] {\n  justify-content: start;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .date-info[_ngcontent-%COMP%] {\n  border-bottom: 1px solid;\n  position: relative;\n  margin: 30px 0px;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .date-info[_ngcontent-%COMP%]   span[_ngcontent-%COMP%] {\n  position: absolute;\n  top: -9px;\n  left: calc(50% - 70px);\n  background: #1d1d1d;\n  padding: 0px 10px;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .time-info[_ngcontent-%COMP%] {\n  font-size: 0.6rem;\n  height: 26px;\n  display: block;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .sent-message[_ngcontent-%COMP%] {\n  background-color: #2f2f33;\n  padding: 10px 10px;\n  border-radius: 8px;\n  margin-bottom: 20px;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .received[_ngcontent-%COMP%] {\n  justify-content: flex-end;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-box[_ngcontent-%COMP%]   .received-message[_ngcontent-%COMP%] {\n  background-color: #06002f;\n  padding: 10px 10px;\n  border-radius: 8px;\n  margin-bottom: 20px;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-form[_ngcontent-%COMP%] {\n  margin-top: 10px;\n  font-size: 0.75rem;\n  color: white;\n  background-color: #2f2f33;\n  border-radius: 7px;\n  padding: 2px 4px;\n}\n\n.message-list[_ngcontent-%COMP%]   .message-form[_ngcontent-%COMP%]   input[_ngcontent-%COMP%] {\n  border: none;\n  width: calc(100% - 40px);\n}\n\n.message-list[_ngcontent-%COMP%]   .message-form[_ngcontent-%COMP%]   .mat-focused[_ngcontent-%COMP%]   .mat-form-field-underline[_ngcontent-%COMP%] {\n  display: none;\n}\n\n  .mat-button {\n  color: white !important;\n}\n\n  .mat-focused .mat-form-field-label {\n  \n  color: white !important;\n}\n\n .mat-form-field-underline {\n  \n  background-color: white !important;\n}\n\n .mat-form-field-ripple {\n  \n  background-color: white !important;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxtZXNzYWdlLXBhbmVsLmNvbXBvbmVudC5zY3NzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBO0VBQ0UsYUFBQTtBQUNGOztBQUVBO0VBQ0UsZUFBQTtFQUNBLFlBQUE7RUFDQSxhQUFBO0VBQ0EsUUFBQTtFQUNBLFdBQUE7RUFDQSx5QkFBQTtFQUNBLHlCQUFBO0VBQ0EsZ0JBQUE7QUFDRjs7QUFDRTtFQUNFLGlCQUFBO0VBQ0Esa0JBQUE7QUFDSjs7QUFHQTtFQUNFLCtCQUFBO0VBQ0EsZ0JBQUE7RUFDQSxnQkFBQTtBQUFGOztBQUVFO0VBQ0UsbUJBQUE7RUFDQSxjQUFBO0VBQ0Esa0JBQUE7QUFBSjs7QUFFSTtFQUNFLHlCQUFBO0VBQ0Esa0JBQUE7RUFDQSxnQkFBQTtBQUFOOztBQUVNO0VBQ0UsWUFBQTtFQUNBLHdCQUFBO0FBQVI7O0FBS0U7RUFDRSxrQkFBQTtFQUNBLFNBQUE7RUFDQSxXQUFBO0FBSEo7O0FBS0k7RUFDRSxlQUFBO0VBQ0EseUJBQUE7QUFITjs7QUFPRTtFQUNFLGVBQUE7RUFDQSxrQkFBQTtFQUNBLGFBQUE7RUFDQSxTQUFBO0VBQ0EsVUFBQTtFQUNBLDZCQUFBO0FBTEo7O0FBT0k7RUFDRSxpQkFBQTtFQUNBLHlCQUFBO0VBQ0EseUJBQUE7RUFDQSxnQkFBQTtFQUNBLFlBQUE7QUFMTjs7QUFPTTtFQUNFLGdCQUFBO0FBTFI7O0FBUU07RUFDRSxnQkFBQTtFQUNBLGNBQUE7QUFOUjs7QUFTTTtFQUNFLDRCQUFBO0FBUFI7O0FBVU07RUFDRSw0QkFBQTtBQVJSOztBQVdNO0VBQ0UsNkJBQUE7QUFUUjs7QUFZTTtFQUNFLDhCQUFBO0FBVlI7O0FBYU07RUFDRSwyQkFBQTtBQVhSOztBQWlCSTtFQUNFLGdCQUFBO0VBQ0EsbUJBQUE7RUFDQSxrQkFBQTtBQWZOOztBQWtCSTtFQUNFLGlCQUFBO0FBaEJOOztBQW1CSTtFQUNFLHlCQUFBO0VBQ0Esa0JBQUE7QUFqQk47O0FBb0JJO0VBQ0UsOEJBQUE7QUFsQk47O0FBcUJJO0VBQ0Usc0JBQUE7RUFDQSxpQkFBQTtBQW5CTjs7QUFzQkk7RUFDRSxzQkFBQTtFQUNBLGlCQUFBO0FBcEJOOztBQXVCSTtFQUNFLGtCQUFBO0VBQ0EsVUFBQTtFQUNBLFFBQUE7RUFDQSxjQUFBO0FBckJOOztBQTBCQTtFQUNFLGdCQUFBO0FBdkJGOztBQXlCRTtFQUNFLDRCQUFBO0VBQ0EsZ0NBQUE7QUF2Qko7O0FBMEJFO0VBQ0UsYUFBQTtFQUNBLGlCQUFBO0VBQ0EsZ0NBQUE7RUFDQSxnQkFBQTtFQUNBLGNBQUE7QUF4Qko7O0FBMEJJO0VBQ0Usc0JBQUE7QUF4Qk47O0FBMkJJO0VBQ0Usd0JBQUE7RUFDQSxrQkFBQTtFQUNBLGdCQUFBO0FBekJOOztBQTJCTTtFQUNFLGtCQUFBO0VBQ0EsU0FBQTtFQUNBLHNCQUFBO0VBQ0EsbUJBQUE7RUFDQSxpQkFBQTtBQXpCUjs7QUE2Qkk7RUFDRSxpQkFBQTtFQUNBLFlBQUE7RUFDQSxjQUFBO0FBM0JOOztBQThCSTtFQUNFLHlCQUFBO0VBQ0Esa0JBQUE7RUFDQSxrQkFBQTtFQUNBLG1CQUFBO0FBNUJOOztBQStCSTtFQUNFLHlCQUFBO0FBN0JOOztBQWdDSTtFQUNFLHlCQUFBO0VBQ0Esa0JBQUE7RUFDQSxrQkFBQTtFQUNBLG1CQUFBO0FBOUJOOztBQWtDRTtFQUNFLGdCQUFBO0VBQ0Esa0JBQUE7RUFDQSxZQUFBO0VBQ0EseUJBQUE7RUFDQSxrQkFBQTtFQUNBLGdCQUFBO0FBaENKOztBQWtDSTtFQUNFLFlBQUE7RUFDQSx3QkFBQTtBQWhDTjs7QUFtQ0k7RUFDRSxhQUFBO0FBakNOOztBQXNDQTtFQUNFLHVCQUFBO0FBbkNGOztBQXNDQTtFQUNFLHdCQUFBO0VBQ0EsdUJBQUE7QUFuQ0Y7O0FBc0NDO0VBQ0MsNEJBQUE7RUFDQSxrQ0FBQTtBQW5DRjs7QUFzQ0E7RUFDQyx5Q0FBQTtFQUNBLGtDQUFBO0FBbkNEIiwiZmlsZSI6Im1lc3NhZ2UtcGFuZWwuY29tcG9uZW50LnNjc3MiLCJzb3VyY2VzQ29udGVudCI6WyJidXR0b246Zm9jdXMge1xyXG4gIG91dGxpbmU6IG5vbmU7XHJcbn1cclxuXHJcbi5tZXNzYWdlLXBhbmVsIHtcclxuICBwb3NpdGlvbjogZml4ZWQ7XHJcbiAgd2lkdGg6IDYyMHB4O1xyXG4gIGhlaWdodDogNDY4cHg7XHJcbiAgdG9wOiAzcHg7XHJcbiAgbGVmdDogMzE3cHg7XHJcbiAgYmFja2dyb3VuZC1jb2xvcjogIzFkMWQxZDtcclxuICBib3JkZXI6IDJweCBzb2xpZCAjYzVjNWM1O1xyXG4gIHBhZGRpbmc6IDVweCA1cHg7XHJcblxyXG4gIC5jb2wge1xyXG4gICAgcGFkZGluZy1sZWZ0OiA1cHg7XHJcbiAgICBwYWRkaW5nLXJpZ2h0OiA1cHg7XHJcbiAgfVxyXG59XHJcblxyXG4uY29udGFjdC1saXN0IHtcclxuICBib3JkZXItcmlnaHQ6IDJweCBzb2xpZCAjNzU3NTdhO1xyXG4gIHBhZGRpbmc6IDVweCA1cHg7XHJcbiAgb3ZlcmZsb3cteTogYXV0bztcclxuXHJcbiAgLnNlYXJjaC1wYWQge1xyXG4gICAgbWFyZ2luLWJvdHRvbTogMzBweDtcclxuICAgIGNvbG9yOiAjZmZmZmZmO1xyXG4gICAgcG9zaXRpb246IHJlbGF0aXZlO1xyXG5cclxuICAgIC5zZWFyY2gtZm9ybSB7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICMyZjJmMzM7XHJcbiAgICAgIGJvcmRlci1yYWRpdXM6IDdweDtcclxuICAgICAgcGFkZGluZzogMnB4IDRweDtcclxuXHJcbiAgICAgIGlucHV0IHtcclxuICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgd2lkdGg6IGNhbGMoMTAwJSAtIDI0cHgpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAucGx1cy1wYWQge1xyXG4gICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgdG9wOiAzMHB4O1xyXG4gICAgcmlnaHQ6IDI1cHg7XHJcblxyXG4gICAgLnBsdXMtYnRuIHtcclxuICAgICAgZm9udC1zaXplOiAyMHB4O1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjMDYwMDJmO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLnNlYXJjaC1yZXN1bHQtcGFkIHtcclxuICAgIG1hcmdpbjogMHB4IDBweDtcclxuICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgIHotaW5kZXg6IDk5OTk7XHJcbiAgICB0b3A6IDYwcHg7XHJcbiAgICBsZWZ0OiA1MHB4O1xyXG4gICAgYmFja2dyb3VuZC1jb2xvcjogdHJhbnNwYXJlbnQ7XHJcbiAgXHJcbiAgICAuc2VhcmNoLXJlc3VsdC1saXN0IHtcclxuICAgICAgcGFkZGluZzogOHB4IDIwcHg7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICMxZDFkMWQ7XHJcbiAgICAgIGJvcmRlcjogMnB4IHNvbGlkICM3NTc1N2E7XHJcbiAgICAgIGJvcmRlci10b3A6IG5vbmU7XHJcbiAgICAgIHdpZHRoOiAxNzBweDtcclxuXHJcbiAgICAgIC5jb2wtNCB7XHJcbiAgICAgICAgcGFkZGluZzogMHB4IDVweDtcclxuICAgICAgfVxyXG4gIFxyXG4gICAgICBwIHtcclxuICAgICAgICB0ZXh0LWFsaWduOiBsZWZ0O1xyXG4gICAgICAgIGNvbG9yOiAjZmZmZmZmO1xyXG4gICAgICB9XHJcblxyXG4gICAgICBwLk9mZmxpbmUge1xyXG4gICAgICAgIGJvcmRlci1yaWdodDogNHB4IHNvbGlkIGdyZXk7XHJcbiAgICAgIH1cclxuICAgICAgXHJcbiAgICAgIHAuSWRsZSB7XHJcbiAgICAgICAgYm9yZGVyLXJpZ2h0OiA0cHggc29saWQgYmx1ZTtcclxuICAgICAgfVxyXG4gIFxyXG4gICAgICBwLlRhbGsge1xyXG4gICAgICAgIGJvcmRlci1yaWdodDogNHB4IHNvbGlkIGdyZWVuO1xyXG4gICAgICB9XHJcbiAgXHJcbiAgICAgIHAuV3JhcCB7XHJcbiAgICAgICAgYm9yZGVyLXJpZ2h0OiA0cHggc29saWQgeWVsbG93O1xyXG4gICAgICB9XHJcbiAgXHJcbiAgICAgIHAuRG5kIHtcclxuICAgICAgICBib3JkZXItcmlnaHQ6IDRweCBzb2xpZCByZWQ7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICB9XHJcblxyXG4gIC5jb250YWN0cy1wYWQge1xyXG4gICAgLmNvbnRhY3QtaXRlbSB7IFxyXG4gICAgICBtYXJnaW4tdG9wOiAxMHB4O1xyXG4gICAgICBtYXJnaW4tYm90dG9tOiAxMHB4O1xyXG4gICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XHJcbiAgICB9XHJcblxyXG4gICAgLmNvbnRhY3QtY29udGVudCB7XHJcbiAgICAgIHBhZGRpbmc6IDVweCAyNXB4O1xyXG4gICAgfVxyXG5cclxuICAgIC5zZWxlY3RlZCB7ICAgICAgXHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICMyZjJmMzM7XHJcbiAgICAgIGJvcmRlci1yYWRpdXM6IDhweDtcclxuICAgIH1cclxuXHJcbiAgICAucmVjZWl2ZWQge1xyXG4gICAgICBib3JkZXItbGVmdDogNHB4IHNvbGlkICM2N2UzNzA7XHJcbiAgICB9XHJcblxyXG4gICAgLmNvbnRhY3QtbmFtZSB7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3RhcnQ7XHJcbiAgICAgIGZvbnQtc2l6ZTogMC44cmVtO1xyXG4gICAgfVxyXG5cclxuICAgIC5jb250YWN0LW51bWJlciB7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3RhcnQ7XHJcbiAgICAgIGZvbnQtc2l6ZTogMC41cmVtO1xyXG4gICAgfVxyXG5cclxuICAgIC5jb250YWN0LW1lbnUge1xyXG4gICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgIHJpZ2h0OiAwcHg7XHJcbiAgICAgIHRvcDogNHB4O1xyXG4gICAgICBjb2xvcjogI2ZmZmZmZjtcclxuICAgIH0gICAgXHJcbiAgfVxyXG59XHJcblxyXG4ubWVzc2FnZS1saXN0IHtcclxuICBwYWRkaW5nOiA1cHggNXB4O1xyXG5cclxuICAuY3VycmVudC1uYW1lIHtcclxuICAgIHBhZGRpbmc6IDEwcHggMTBweCAxNXB4IDEwcHg7XHJcbiAgICBib3JkZXItYm90dG9tOiAycHggc29saWQgIzc1NzU3YTtcclxuICB9XHJcblxyXG4gIC5tZXNzYWdlLWJveCB7XHJcbiAgICBoZWlnaHQ6IDM0MHB4O1xyXG4gICAgcGFkZGluZzogMTBweCA1cHg7XHJcbiAgICBib3JkZXItYm90dG9tOiAycHggc29saWQgIzc1NzU3YTtcclxuICAgIG92ZXJmbG93LXk6IGF1dG87XHJcbiAgICBjb2xvcjogI2ZmZmZmZjtcclxuXHJcbiAgICAucm93IHtcclxuICAgICAganVzdGlmeS1jb250ZW50OiBzdGFydDtcclxuICAgIH1cclxuXHJcbiAgICAuZGF0ZS1pbmZvIHsgICAgICBcclxuICAgICAgYm9yZGVyLWJvdHRvbTogMXB4IHNvbGlkO1xyXG4gICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XHJcbiAgICAgIG1hcmdpbjogMzBweCAwcHg7XHJcblxyXG4gICAgICBzcGFuIHtcclxuICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgICAgdG9wOiAtOXB4O1xyXG4gICAgICAgIGxlZnQ6IGNhbGMoNTAlIC0gNzBweCk7XHJcbiAgICAgICAgYmFja2dyb3VuZDogIzFkMWQxZDtcclxuICAgICAgICBwYWRkaW5nOiAwcHggMTBweDtcclxuICAgICAgfVxyXG4gICAgfVxyXG5cclxuICAgIC50aW1lLWluZm8ge1xyXG4gICAgICBmb250LXNpemU6IDAuNnJlbTtcclxuICAgICAgaGVpZ2h0OiAyNnB4O1xyXG4gICAgICBkaXNwbGF5OiBibG9jaztcclxuICAgIH1cclxuXHJcbiAgICAuc2VudC1tZXNzYWdlIHtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzJmMmYzMztcclxuICAgICAgcGFkZGluZzogMTBweCAxMHB4O1xyXG4gICAgICBib3JkZXItcmFkaXVzOiA4cHg7XHJcbiAgICAgIG1hcmdpbi1ib3R0b206IDIwcHg7XHJcbiAgICB9XHJcblxyXG4gICAgLnJlY2VpdmVkIHtcclxuICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgIH1cclxuXHJcbiAgICAucmVjZWl2ZWQtbWVzc2FnZSB7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICMwNjAwMmY7XHJcbiAgICAgIHBhZGRpbmc6IDEwcHggMTBweDtcclxuICAgICAgYm9yZGVyLXJhZGl1czogOHB4O1xyXG4gICAgICBtYXJnaW4tYm90dG9tOiAyMHB4O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLm1lc3NhZ2UtZm9ybSB7XHJcbiAgICBtYXJnaW4tdG9wOiAxMHB4O1xyXG4gICAgZm9udC1zaXplOiAwLjc1cmVtO1xyXG4gICAgY29sb3I6IHdoaXRlO1xyXG4gICAgYmFja2dyb3VuZC1jb2xvcjogIzJmMmYzMztcclxuICAgIGJvcmRlci1yYWRpdXM6IDdweDtcclxuICAgIHBhZGRpbmc6IDJweCA0cHg7XHJcblxyXG4gICAgaW5wdXQgeyAgICAgIFxyXG4gICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgIHdpZHRoOiBjYWxjKDEwMCUgLSA0MHB4KTtcclxuICAgIH1cclxuICAgIFxyXG4gICAgLm1hdC1mb2N1c2VkIC5tYXQtZm9ybS1maWVsZC11bmRlcmxpbmUge1xyXG4gICAgICBkaXNwbGF5OiBub25lO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG5cclxuOjpuZy1kZWVwIC5tYXQtYnV0dG9ue1xyXG4gIGNvbG9yOiB3aGl0ZSAhaW1wb3J0YW50O1xyXG59XHJcblxyXG46Om5nLWRlZXAgLm1hdC1mb2N1c2VkIC5tYXQtZm9ybS1maWVsZC1sYWJlbCB7XHJcbiAgLypjaGFuZ2UgY29sb3Igb2YgbGFiZWwqL1xyXG4gIGNvbG9yOiB3aGl0ZSAhaW1wb3J0YW50O1xyXG4gfVxyXG5cclxuIDo6bmctZGVlcC5tYXQtZm9ybS1maWVsZC11bmRlcmxpbmUge1xyXG4gIC8qY2hhbmdlIGNvbG9yIG9mIHVuZGVybGluZSovXHJcbiAgYmFja2dyb3VuZC1jb2xvcjogd2hpdGUgIWltcG9ydGFudDtcclxufSBcclxuXHJcbjo6bmctZGVlcC5tYXQtZm9ybS1maWVsZC1yaXBwbGUge1xyXG4gLypjaGFuZ2UgY29sb3Igb2YgdW5kZXJsaW5lIHdoZW4gZm9jdXNlZCovXHJcbiBiYWNrZ3JvdW5kLWNvbG9yOiB3aGl0ZSAhaW1wb3J0YW50OztcclxufSJdfQ== */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](MessagePanelComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-message-panel',
                templateUrl: './message-panel.component.html',
                styleUrls: ['./message-panel.component.scss']
            }]
    }], function () { return [{ type: _services_pbxcontrol_service__WEBPACK_IMPORTED_MODULE_2__["PbxControlService"] }]; }, { messages: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["ViewChildren"],
            args: ['messages']
        }], scrollMe: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["ViewChild"],
            args: ['scrollMe']
        }], sendMessage: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], changeSelExtension: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], hidePanel: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], curName: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], extensionsForReceived: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], messageContacts: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], phoneContacts: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }] }); })();


/***/ }),

/***/ "V4iC":
/*!***********************************************!*\
  !*** ./src/app/reducers/phoneuser.reducer.ts ***!
  \***********************************************/
/*! exports provided: initialState, reducer, getPhoneUser */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "initialState", function() { return initialState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "reducer", function() { return reducer; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getPhoneUser", function() { return getPhoneUser; });
/* harmony import */ var _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./../actions/phoneuser.actions */ "7qFf");

const initialState = {
    user: null,
    loading: false,
    error: null
};
function reducer(state = initialState, action) {
    switch (action.type) {
        case _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneUserBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneUserSuccess: {
            return Object.assign(Object.assign({}, state), { loading: false, user: action.payload.user });
        }
        case _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneUserFailer: {
            return Object.assign(Object.assign({}, state), { loading: false, error: action.payload.error });
        }
        case _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].UpdatePhoneUserBegin: {
            return Object.assign(Object.assign({}, state), { loading: false, user: action.payload.user });
        }
        default: {
            return state;
        }
    }
}
const getPhoneUser = (state) => state.user;


/***/ }),

/***/ "V6EA":
/*!***************************************************************!*\
  !*** ./src/app/utilities/platform/web/transport/transport.ts ***!
  \***************************************************************/
/*! exports provided: Transport */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "Transport", function() { return Transport; });
/* harmony import */ var sip_js__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! sip.js */ "KskH");
/* harmony import */ var sip_js_lib_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! sip.js/lib/core */ "ehgG");




/**
 * Transport for SIP over secure WebSocket (WSS).
 * @public
 */
class Transport {
    constructor(logger, options) {
        this._state = sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected;
        this.connectTimeout = null;
        this.keepAliveInterval = null;
        this.keepAliveDebounceTimeout = null;
        this.transitioningState = false;
        // state emitter
        this._stateEventEmitter = new sip_js__WEBPACK_IMPORTED_MODULE_0__["EmitterImpl"]();
        // logger
        this.logger = logger;
        // guard deprecated options (remove this in version 16.x)
        if (options) {
            // eslint-disable-next-line @typescript-eslint/no-explicit-any
            const optionsDeprecated = options;
            const wsServersDeprecated = optionsDeprecated === null || optionsDeprecated === void 0 ? void 0 : optionsDeprecated.wsServers;
            const maxReconnectionAttemptsDeprecated = optionsDeprecated === null || optionsDeprecated === void 0 ? void 0 : optionsDeprecated.maxReconnectionAttempts;
            if (wsServersDeprecated !== undefined) {
                const deprecatedMessage = `The transport option "wsServers" as has apparently been specified and has been deprecated. ` +
                    `It will no longer be available starting with SIP.js release 0.16.0. Please update accordingly.`;
                this.logger.warn(deprecatedMessage);
            }
            if (maxReconnectionAttemptsDeprecated !== undefined) {
                const deprecatedMessage = `The transport option "maxReconnectionAttempts" as has apparently been specified and has been deprecated. ` +
                    `It will no longer be available starting with SIP.js release 0.16.0. Please update accordingly.`;
                this.logger.warn(deprecatedMessage);
            }
            // hack
            if (wsServersDeprecated && !options.server) {
                if (typeof wsServersDeprecated === `string`) {
                    options.server = wsServersDeprecated;
                }
                if (wsServersDeprecated instanceof Array) {
                    options.server = wsServersDeprecated[0];
                }
            }
        }
        // initialize configuration
        this.configuration = Object.assign(Object.assign({}, Transport.defaultOptions), options);
        // validate server URL
        const url = this.configuration.server;
        const parsed = sip_js_lib_core__WEBPACK_IMPORTED_MODULE_1__["Grammar"].parse(url, `absoluteURI`);
        if (parsed === -1) {
            this.logger.error(`Invalid WebSocket Server URL "${url}"`);
            throw new Error(`Invalid WebSocket Server URL`);
        }
        if (![`wss`, `ws`, `udp`].includes(parsed.scheme)) {
            this.logger.error(`Invalid scheme in WebSocket Server URL "${url}"`);
            throw new Error(`Invalid scheme in WebSocket Server URL`);
        }
        this._protocol = parsed.scheme.toUpperCase();
    }
    dispose() {
        return this.disconnect();
    }
    /**
     * The protocol.
     *
     * @remarks
     * Formatted as defined for the Via header sent-protocol transport.
     * https://tools.ietf.org/html/rfc3261#section-20.42
     */
    get protocol() {
        return this._protocol;
    }
    /**
     * The URL of the WebSocket Server.
     */
    get server() {
        return this.configuration.server;
    }
    /**
     * Transport state.
     */
    get state() {
        return this._state;
    }
    /**
     * Transport state change emitter.
     */
    get stateChange() {
        return this._stateEventEmitter;
    }
    /**
     * The WebSocket.
     */
    get ws() {
        return this._ws;
    }
    /**
     * Connect to network.
     * Resolves once connected. Otherwise rejects with an Error.
     */
    connect() {
        return this._connect();
    }
    /**
     * Disconnect from network.
     * Resolves once disconnected. Otherwise rejects with an Error.
     */
    disconnect() {
        return this._disconnect();
    }
    /**
     * Returns true if the `state` equals "Connected".
     * @remarks
     * This is equivalent to `state === TransportState.Connected`.
     */
    isConnected() {
        return this.state === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected;
    }
    /**
     * Sends a message.
     * Resolves once message is sent. Otherwise rejects with an Error.
     * @param message - Message to send.
     */
    send(message) {
        // Error handling is independent of whether the message was a request or
        // response.
        //
        // If the transport user asks for a message to be sent over an
        // unreliable transport, and the result is an ICMP error, the behavior
        // depends on the type of ICMP error.  Host, network, port or protocol
        // unreachable errors, or parameter problem errors SHOULD cause the
        // transport layer to inform the transport user of a failure in sending.
        // Source quench and TTL exceeded ICMP errors SHOULD be ignored.
        //
        // If the transport user asks for a request to be sent over a reliable
        // transport, and the result is a connection failure, the transport
        // layer SHOULD inform the transport user of a failure in sending.
        // https://tools.ietf.org/html/rfc3261#section-18.4
        return this._send(message);
    }
    _connect() {
        this.logger.log(`Connecting ${this.server}`);
        switch (this.state) {
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting:
                // If `state` is "Connecting", `state` MUST NOT transition before returning.
                if (this.transitioningState) {
                    return Promise.reject(this.transitionLoopDetectedError(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting));
                }
                if (!this.connectPromise) {
                    throw new Error(`Connect promise must be defined.`);
                }
                return this.connectPromise; // Already connecting
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected:
                // If `state` is "Connected", `state` MUST NOT transition before returning.
                if (this.transitioningState) {
                    return Promise.reject(this.transitionLoopDetectedError(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting));
                }
                if (this.connectPromise) {
                    throw new Error(`Connect promise must not be defined.`);
                }
                return Promise.resolve(); // Already connected
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting:
                // If `state` is "Disconnecting", `state` MUST transition to "Connecting" before returning
                if (this.connectPromise) {
                    throw new Error(`Connect promise must not be defined.`);
                }
                try {
                    this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting);
                }
                catch (e) {
                    if (e instanceof sip_js__WEBPACK_IMPORTED_MODULE_0__["StateTransitionError"]) {
                        return Promise.reject(e); // Loop detected
                    }
                    throw e;
                }
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected:
                // If `state` is "Disconnected" `state` MUST transition to "Connecting" before returning
                if (this.connectPromise) {
                    throw new Error(`Connect promise must not be defined.`);
                }
                try {
                    this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting);
                }
                catch (e) {
                    if (e instanceof sip_js__WEBPACK_IMPORTED_MODULE_0__["StateTransitionError"]) {
                        return Promise.reject(e); // Loop detected
                    }
                    throw e;
                }
                break;
            default:
                throw new Error(`Unknown state`);
        }
        let ws;
        try {
            // WebSocket()
            // https://developer.mozilla.org/en-US/docs/Web/API/WebSocket/WebSocket
            ws = new WebSocket(this.server, `sip`);
            ws.binaryType = `arraybuffer`; // set data type of received binary messages
            ws.addEventListener(`close`, (ev) => this.onWebSocketClose(ev, ws));
            ws.addEventListener(`error`, (ev) => this.onWebSocketError(ev, ws));
            ws.addEventListener(`open`, (ev) => this.onWebSocketOpen(ev, ws));
            ws.addEventListener(`message`, (ev) => this.onWebSocketMessage(ev, ws));
            this._ws = ws;
        }
        catch (error) {
            this._ws = undefined;
            this.logger.error(`WebSocket construction failed.`);
            this.logger.error(error);
            return new Promise((resolve, reject) => {
                this.connectResolve = resolve;
                this.connectReject = reject;
                // The `state` MUST transition to "Disconnecting" or "Disconnected" before rejecting
                this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected, error);
            });
        }
        this.connectPromise = new Promise((resolve, reject) => {
            this.connectResolve = resolve;
            this.connectReject = reject;
            this.connectTimeout = setTimeout(() => {
                this.logger.warn(`Connect timed out. ` +
                    `Exceeded time set in configuration.connectionTimeout: ` +
                    this.configuration.connectionTimeout +
                    `s.`);
                ws.close(1000); // careful here to use a local reference instead of this._ws
            }, this.configuration.connectionTimeout * 1000);
        });
        return this.connectPromise;
    }
    _disconnect() {
        this.logger.log(`Disconnecting ${this.server}`);
        switch (this.state) {
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting:
                // If `state` is "Connecting", `state` MUST transition to "Disconnecting" before returning.
                if (this.disconnectPromise) {
                    throw new Error(`Disconnect promise must not be defined.`);
                }
                try {
                    this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting);
                }
                catch (e) {
                    if (e instanceof sip_js__WEBPACK_IMPORTED_MODULE_0__["StateTransitionError"]) {
                        return Promise.reject(e); // Loop detected
                    }
                    throw e;
                }
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected:
                // If `state` is "Connected", `state` MUST transition to "Disconnecting" before returning.
                if (this.disconnectPromise) {
                    throw new Error(`Disconnect promise must not be defined.`);
                }
                try {
                    this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting);
                }
                catch (e) {
                    if (e instanceof sip_js__WEBPACK_IMPORTED_MODULE_0__["StateTransitionError"]) {
                        return Promise.reject(e); // Loop detected
                    }
                    throw e;
                }
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting:
                // If `state` is "Disconnecting", `state` MUST NOT transition before returning.
                if (this.transitioningState) {
                    return Promise.reject(this.transitionLoopDetectedError(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting));
                }
                if (!this.disconnectPromise) {
                    throw new Error(`Disconnect promise must be defined.`);
                }
                return this.disconnectPromise; // Already disconnecting
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected:
                // If `state` is "Disconnected", `state` MUST NOT transition before returning.
                if (this.transitioningState) {
                    return Promise.reject(this.transitionLoopDetectedError(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting));
                }
                if (this.disconnectPromise) {
                    throw new Error(`Disconnect promise must not be defined.`);
                }
                return Promise.resolve(); // Already disconnected
            default:
                throw new Error(`Unknown state`);
        }
        if (!this._ws) {
            throw new Error(`WebSocket must be defined.`);
        }
        const ws = this._ws;
        this.disconnectPromise = new Promise((resolve, reject) => {
            this.disconnectResolve = resolve;
            this.disconnectReject = reject;
            try {
                // WebSocket.close()
                // https://developer.mozilla.org/en-US/docs/Web/API/WebSocket/close
                ws.close(1000); // careful here to use a local reference instead of this._ws
            }
            catch (error) {
                // Treating this as a coding error as it apparently can only happen
                // if you pass close() invalid parameters (so it should never happen)
                this.logger.error(`WebSocket close failed.`);
                this.logger.error(error);
                throw error;
            }
        });
        return this.disconnectPromise;
    }
    _send(message) {
        if (this.configuration.traceSip === true) {
            this.logger.log(`Sending WebSocket message:\n\n` + message + `\n`);
        }
        if (this._state !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected) {
            return Promise.reject(new Error(`Not connected.`));
        }
        if (!this._ws) {
            throw new Error(`WebSocket undefined.`);
        }
        try {
            // WebSocket.send()
            // https://developer.mozilla.org/en-US/docs/Web/API/WebSocket/send
            this._ws.send(message);
        }
        catch (error) {
            if (error instanceof Error) {
                return Promise.reject(error);
            }
            return Promise.reject(new Error(`WebSocket send failed.`));
        }
        return Promise.resolve();
    }
    /**
     * WebSocket "onclose" event handler.
     * @param ev - Event.
     */
    onWebSocketClose(ev, ws) {
        if (ws !== this._ws) {
            return;
        }
        const message = `WebSocket closed ${this.server} (code: ${ev.code})`;
        const error = !this.disconnectPromise ? new Error(message) : undefined;
        if (error) {
            this.logger.warn(`WebSocket closed unexpectedly`);
        }
        this.logger.log(message);
        // We are about to transition to disconnected, so clear our web socket
        this._ws = undefined;
        // The `state` MUST transition to "Disconnected" before resolving (assuming `state` is not already "Disconnected").
        this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected, error);
    }
    /**
     * WebSocket "onerror" event handler.
     * @param ev - Event.
     */
    onWebSocketError(ev, ws) {
        if (ws !== this._ws) {
            return;
        }
        this.logger.error(`WebSocket error occurred.`);
    }
    /**
     * WebSocket "onmessage" event handler.
     * @param ev - Event.
     */
    onWebSocketMessage(ev, ws) {
        if (ws !== this._ws) {
            return;
        }
        const data = ev.data;
        let finishedData;
        // CRLF Keep Alive response from server. Clear our keep alive timeout.
        if (/^(\r\n)+$/.test(data)) {
            this.clearKeepAliveTimeout();
            if (this.configuration.traceSip === true) {
                this.logger.log(`Received WebSocket message with CRLF Keep Alive response`);
            }
            return;
        }
        if (!data) {
            this.logger.warn(`Received empty message, discarding...`);
            return;
        }
        if (typeof data !== `string`) {
            // WebSocket binary message.
            try {
                finishedData = new TextDecoder().decode(new Uint8Array(data));
                // TextDecoder (above) is not supported by old browsers, but it correctly decodes UTF-8.
                // The line below is an ISO 8859-1 (Latin 1) decoder, so just UTF-8 code points that are 1 byte.
                // It's old code and works in old browsers (IE), so leaving it here in a comment in case someone needs it.
                // finishedData = String.fromCharCode.apply(null, (new Uint8Array(data) as unknown as Array<number>));
            }
            catch (err) {
                this.logger.error(err);
                this.logger.error(`Received WebSocket binary message failed to be converted into string, message discarded`);
                return;
            }
            if (this.configuration.traceSip === true) {
                this.logger.log(`Received WebSocket binary message:\n\n` + finishedData + `\n`);
            }
        }
        else {
            // WebSocket text message.
            finishedData = data;
            if (this.configuration.traceSip === true) {
                this.logger.log(`Received WebSocket text message:\n\n` + finishedData + `\n`);
            }
        }
        if (this.state !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected) {
            this.logger.warn(`Received message while not connected, discarding...`);
            return;
        }
        if (this.onMessage) {
            try {
                this.onMessage(finishedData);
            }
            catch (e) {
                this.logger.error(e);
                this.logger.error(`Exception thrown by onMessage callback`);
                throw e; // rethrow unhandled exception
            }
        }
    }
    /**
     * WebSocket "onopen" event handler.
     * @param ev - Event.
     */
    onWebSocketOpen(ev, ws) {
        if (ws !== this._ws) {
            return;
        }
        if (this._state === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting) {
            this.logger.log(`WebSocket opened ${this.server}`);
            this.transitionState(sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected);
        }
    }
    /**
     * Helper function to generate an Error.
     * @param state - State transitioning to.
     */
    transitionLoopDetectedError(state) {
        let message = `A state transition loop has been detected.`;
        message += ` An attempt to transition from ${this._state} to ${state} before the prior transition completed.`;
        message += ` Perhaps you are synchronously calling connect() or disconnect() from a callback or state change handler?`;
        this.logger.error(message);
        return new sip_js__WEBPACK_IMPORTED_MODULE_0__["StateTransitionError"](`Loop detected.`);
    }
    /**
     * Transition transport state.
     * @internal
     */
    transitionState(newState, error) {
        const invalidTransition = () => {
            throw new Error(`Invalid state transition from ${this._state} to ${newState}`);
        };
        if (this.transitioningState) {
            throw this.transitionLoopDetectedError(newState);
        }
        this.transitioningState = true;
        // Validate state transition
        switch (this._state) {
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting:
                if (newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected &&
                    newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting &&
                    newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected) {
                    invalidTransition();
                }
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected:
                if (newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting && newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected) {
                    invalidTransition();
                }
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting:
                if (newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting && newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected) {
                    invalidTransition();
                }
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected:
                if (newState !== sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting) {
                    invalidTransition();
                }
                break;
            default:
                throw new Error(`Unknown state.`);
        }
        // Update state
        const oldState = this._state;
        this._state = newState;
        // Local copies of connect promises (guarding against callbacks changing them indirectly)
        // const connectPromise = this.connectPromise;
        const connectResolve = this.connectResolve;
        const connectReject = this.connectReject;
        // Reset connect promises if no longer connecting
        if (oldState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting) {
            this.connectPromise = undefined;
            this.connectResolve = undefined;
            this.connectReject = undefined;
        }
        // Local copies of disconnect promises (guarding against callbacks changing them indirectly)
        // const disconnectPromise = this.disconnectPromise;
        const disconnectResolve = this.disconnectResolve;
        const disconnectReject = this.disconnectReject;
        // Reset disconnect promises if no longer disconnecting
        if (oldState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting) {
            this.disconnectPromise = undefined;
            this.disconnectResolve = undefined;
            this.disconnectReject = undefined;
        }
        // Clear any outstanding connect timeout
        if (this.connectTimeout) {
            clearTimeout(this.connectTimeout);
            this.connectTimeout = undefined;
        }
        this.logger.log(`Transitioned from ${oldState} to ${this._state}`);
        this._stateEventEmitter.emit(this._state);
        //  Transition to Connected
        if (newState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected) {
            this.startSendingKeepAlives();
            if (this.onConnect) {
                try {
                    this.onConnect();
                }
                catch (e) {
                    this.logger.error(e);
                    this.logger.error(`Exception thrown by onConnect callback`);
                    throw e; // rethrow unhandled exception
                }
            }
        }
        //  Transition from Connected
        if (oldState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected) {
            this.stopSendingKeepAlives();
            if (this.onDisconnect) {
                try {
                    if (error) {
                        this.onDisconnect(error);
                    }
                    else {
                        this.onDisconnect();
                    }
                }
                catch (e) {
                    this.logger.error(e);
                    this.logger.error(`Exception thrown by onDisconnect callback`);
                    throw e; // rethrow unhandled exception
                }
            }
        }
        // Complete connect promise
        if (oldState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connecting) {
            if (!connectResolve) {
                throw new Error(`Connect resolve undefined.`);
            }
            if (!connectReject) {
                throw new Error(`Connect reject undefined.`);
            }
            newState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Connected ? connectResolve() : connectReject(error || new Error(`Connect aborted.`));
        }
        // Complete disconnect promise
        if (oldState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnecting) {
            if (!disconnectResolve) {
                throw new Error(`Disconnect resolve undefined.`);
            }
            if (!disconnectReject) {
                throw new Error(`Disconnect reject undefined.`);
            }
            newState === sip_js__WEBPACK_IMPORTED_MODULE_0__["TransportState"].Disconnected
                ? disconnectResolve()
                : disconnectReject(error || new Error(`Disconnect aborted.`));
        }
        this.transitioningState = false;
    }
    // TODO: Review "KeepAlive Stuff".
    // It is not clear if it works and there are no tests for it.
    // It was blindly lifted the keep alive code unchanged from earlier transport code.
    //
    // From the RFC...
    //
    // SIP WebSocket Clients and Servers may keep their WebSocket
    // connections open by sending periodic WebSocket "Ping" frames as
    // described in [RFC6455], Section 5.5.2.
    // ...
    // The indication and use of the CRLF NAT keep-alive mechanism defined
    // for SIP connection-oriented transports in [RFC5626], Section 3.5.1 or
    // [RFC6223] are, of course, usable over the transport defined in this
    // specification.
    // https://tools.ietf.org/html/rfc7118#section-6
    //
    // and...
    //
    // The Ping frame contains an opcode of 0x9.
    // https://tools.ietf.org/html/rfc6455#section-5.5.2
    //
    // ==============================
    // KeepAlive Stuff
    // ==============================
    clearKeepAliveTimeout() {
        if (this.keepAliveDebounceTimeout) {
            clearTimeout(this.keepAliveDebounceTimeout);
        }
        this.keepAliveDebounceTimeout = undefined;
    }
    /**
     * Send a keep-alive (a double-CRLF sequence).
     */
    sendKeepAlive() {
        if (this.keepAliveDebounceTimeout) {
            // We already have an outstanding keep alive, do not send another.
            return Promise.resolve();
        }
        this.keepAliveDebounceTimeout = setTimeout(() => {
            this.clearKeepAliveTimeout();
        }, this.configuration.keepAliveDebounce * 1000);
        return this.send(`\r\n\r\n`);
    }
    /**
     * Start sending keep-alives.
     */
    startSendingKeepAlives() {
        // Compute an amount of time in seconds to wait before sending another keep-alive.
        const computeKeepAliveTimeout = (upperBound) => {
            const lowerBound = upperBound * 0.8;
            return 1000 * (Math.random() * (upperBound - lowerBound) + lowerBound);
        };
        if (this.configuration.keepAliveInterval && !this.keepAliveInterval) {
            this.keepAliveInterval = setInterval(() => {
                this.sendKeepAlive();
                this.startSendingKeepAlives();
            }, computeKeepAliveTimeout(this.configuration.keepAliveInterval));
        }
    }
    /**
     * Stop sending keep-alives.
     */
    stopSendingKeepAlives() {
        if (this.keepAliveInterval) {
            clearInterval(this.keepAliveInterval);
        }
        if (this.keepAliveDebounceTimeout) {
            clearTimeout(this.keepAliveDebounceTimeout);
        }
        this.keepAliveInterval = undefined;
        this.keepAliveDebounceTimeout = undefined;
    }
}
Transport.defaultOptions = {
    server: ``,
    connectionTimeout: 5,
    keepAliveInterval: 0,
    keepAliveDebounce: 10,
    traceSip: true
};


/***/ }),

/***/ "ZAI4":
/*!*******************************!*\
  !*** ./src/app/app.module.ts ***!
  \*******************************/
/*! exports provided: AppModule */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AppModule", function() { return AppModule; });
/* harmony import */ var _angular_platform_browser__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/platform-browser */ "jhN1");
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _app_routing_module__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./app-routing.module */ "vY5A");
/* harmony import */ var _app_component__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ./app.component */ "Sy1n");
/* harmony import */ var _ngrx_store__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @ngrx/store */ "l7P3");
/* harmony import */ var _angular_common_http__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @angular/common/http */ "tk/3");
/* harmony import */ var _ngrx_effects__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! @ngrx/effects */ "9jGm");
/* harmony import */ var _reducers__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! ./reducers */ "IGZg");
/* harmony import */ var _effects__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ./effects */ "h6ZN");
/* harmony import */ var _angular_platform_browser_animations__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! @angular/platform-browser/animations */ "R1ws");
/* harmony import */ var _angular_forms__WEBPACK_IMPORTED_MODULE_10__ = __webpack_require__(/*! @angular/forms */ "3Pt+");
/* harmony import */ var _material_module__WEBPACK_IMPORTED_MODULE_11__ = __webpack_require__(/*! ./material.module */ "vvyD");
/* harmony import */ var ng_click_outside__WEBPACK_IMPORTED_MODULE_12__ = __webpack_require__(/*! ng-click-outside */ "Hicy");
/* harmony import */ var _components_phone_panel_phone_panel_component__WEBPACK_IMPORTED_MODULE_13__ = __webpack_require__(/*! ./components/phone-panel/phone-panel.component */ "Bkfa");
/* harmony import */ var _components_line_info_line_info_component__WEBPACK_IMPORTED_MODULE_14__ = __webpack_require__(/*! ./components/line-info/line-info.component */ "hOYA");
/* harmony import */ var _components_phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_15__ = __webpack_require__(/*! ./components/phone-control/phone-control.component */ "4QAd");
/* harmony import */ var _components_user_info_user_info_component__WEBPACK_IMPORTED_MODULE_16__ = __webpack_require__(/*! ./components/user-info/user-info.component */ "hrvI");
/* harmony import */ var _components_dial_pad_dial_pad_component__WEBPACK_IMPORTED_MODULE_17__ = __webpack_require__(/*! ./components/dial-pad/dial-pad.component */ "kXkJ");
/* harmony import */ var _components_misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_18__ = __webpack_require__(/*! ./components/misc-control/misc-control.component */ "QBJJ");
/* harmony import */ var _components_message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_19__ = __webpack_require__(/*! ./components/message-panel/message-panel.component */ "T66i");
/* harmony import */ var _components_popup_phone_popup_phone_component__WEBPACK_IMPORTED_MODULE_20__ = __webpack_require__(/*! ./components/popup-phone/popup-phone.component */ "5iaO");
























class AppModule {
}
AppModule.ɵmod = _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineNgModule"]({ type: AppModule, bootstrap: [_app_component__WEBPACK_IMPORTED_MODULE_3__["AppComponent"]] });
AppModule.ɵinj = _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵdefineInjector"]({ factory: function AppModule_Factory(t) { return new (t || AppModule)(); }, providers: [], imports: [[
            _angular_platform_browser__WEBPACK_IMPORTED_MODULE_0__["BrowserModule"],
            _app_routing_module__WEBPACK_IMPORTED_MODULE_2__["AppRoutingModule"],
            _angular_common_http__WEBPACK_IMPORTED_MODULE_5__["HttpClientModule"],
            _ngrx_store__WEBPACK_IMPORTED_MODULE_4__["StoreModule"].forRoot(_reducers__WEBPACK_IMPORTED_MODULE_7__["reducers"], { metaReducers: _reducers__WEBPACK_IMPORTED_MODULE_7__["metaReducers"] }),
            _ngrx_effects__WEBPACK_IMPORTED_MODULE_6__["EffectsModule"].forRoot(_effects__WEBPACK_IMPORTED_MODULE_8__["effects"]),
            _angular_platform_browser_animations__WEBPACK_IMPORTED_MODULE_9__["BrowserAnimationsModule"],
            _angular_forms__WEBPACK_IMPORTED_MODULE_10__["FormsModule"],
            _material_module__WEBPACK_IMPORTED_MODULE_11__["MaterialModule"],
            ng_click_outside__WEBPACK_IMPORTED_MODULE_12__["ClickOutsideModule"],
        ]] });
(function () { (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵɵsetNgModuleScope"](AppModule, { declarations: [_app_component__WEBPACK_IMPORTED_MODULE_3__["AppComponent"],
        _components_phone_panel_phone_panel_component__WEBPACK_IMPORTED_MODULE_13__["PhonePanelComponent"],
        _components_line_info_line_info_component__WEBPACK_IMPORTED_MODULE_14__["LineInfoComponent"],
        _components_phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_15__["PhoneControlComponent"],
        _components_user_info_user_info_component__WEBPACK_IMPORTED_MODULE_16__["UserInfoComponent"],
        _components_dial_pad_dial_pad_component__WEBPACK_IMPORTED_MODULE_17__["DialPadComponent"],
        _components_misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_18__["MiscControlComponent"],
        _components_message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_19__["MessagePanelComponent"],
        _components_popup_phone_popup_phone_component__WEBPACK_IMPORTED_MODULE_20__["PopupPhoneComponent"]], imports: [_angular_platform_browser__WEBPACK_IMPORTED_MODULE_0__["BrowserModule"],
        _app_routing_module__WEBPACK_IMPORTED_MODULE_2__["AppRoutingModule"],
        _angular_common_http__WEBPACK_IMPORTED_MODULE_5__["HttpClientModule"], _ngrx_store__WEBPACK_IMPORTED_MODULE_4__["StoreRootModule"], _ngrx_effects__WEBPACK_IMPORTED_MODULE_6__["EffectsRootModule"], _angular_platform_browser_animations__WEBPACK_IMPORTED_MODULE_9__["BrowserAnimationsModule"],
        _angular_forms__WEBPACK_IMPORTED_MODULE_10__["FormsModule"],
        _material_module__WEBPACK_IMPORTED_MODULE_11__["MaterialModule"],
        ng_click_outside__WEBPACK_IMPORTED_MODULE_12__["ClickOutsideModule"]] }); })();
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_1__["ɵsetClassMetadata"](AppModule, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_1__["NgModule"],
        args: [{
                declarations: [
                    _app_component__WEBPACK_IMPORTED_MODULE_3__["AppComponent"],
                    _components_phone_panel_phone_panel_component__WEBPACK_IMPORTED_MODULE_13__["PhonePanelComponent"],
                    _components_line_info_line_info_component__WEBPACK_IMPORTED_MODULE_14__["LineInfoComponent"],
                    _components_phone_control_phone_control_component__WEBPACK_IMPORTED_MODULE_15__["PhoneControlComponent"],
                    _components_user_info_user_info_component__WEBPACK_IMPORTED_MODULE_16__["UserInfoComponent"],
                    _components_dial_pad_dial_pad_component__WEBPACK_IMPORTED_MODULE_17__["DialPadComponent"],
                    _components_misc_control_misc_control_component__WEBPACK_IMPORTED_MODULE_18__["MiscControlComponent"],
                    _components_message_panel_message_panel_component__WEBPACK_IMPORTED_MODULE_19__["MessagePanelComponent"],
                    _components_popup_phone_popup_phone_component__WEBPACK_IMPORTED_MODULE_20__["PopupPhoneComponent"],
                ],
                imports: [
                    _angular_platform_browser__WEBPACK_IMPORTED_MODULE_0__["BrowserModule"],
                    _app_routing_module__WEBPACK_IMPORTED_MODULE_2__["AppRoutingModule"],
                    _angular_common_http__WEBPACK_IMPORTED_MODULE_5__["HttpClientModule"],
                    _ngrx_store__WEBPACK_IMPORTED_MODULE_4__["StoreModule"].forRoot(_reducers__WEBPACK_IMPORTED_MODULE_7__["reducers"], { metaReducers: _reducers__WEBPACK_IMPORTED_MODULE_7__["metaReducers"] }),
                    _ngrx_effects__WEBPACK_IMPORTED_MODULE_6__["EffectsModule"].forRoot(_effects__WEBPACK_IMPORTED_MODULE_8__["effects"]),
                    _angular_platform_browser_animations__WEBPACK_IMPORTED_MODULE_9__["BrowserAnimationsModule"],
                    _angular_forms__WEBPACK_IMPORTED_MODULE_10__["FormsModule"],
                    _material_module__WEBPACK_IMPORTED_MODULE_11__["MaterialModule"],
                    ng_click_outside__WEBPACK_IMPORTED_MODULE_12__["ClickOutsideModule"],
                ],
                providers: [],
                bootstrap: [_app_component__WEBPACK_IMPORTED_MODULE_3__["AppComponent"]]
            }]
    }], null, null); })();


/***/ }),

/***/ "guWf":
/*!**********************************************************!*\
  !*** ./src/app/utilities/platform/web/end-user/index.ts ***!
  \**********************************************************/
/*! exports provided: EndUser */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _end_user__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./end-user */ "kqcc");
/* harmony reexport (safe) */ __webpack_require__.d(__webpack_exports__, "EndUser", function() { return _end_user__WEBPACK_IMPORTED_MODULE_0__["EndUser"]; });

/* harmony import */ var _end_user_delegate__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./end-user-delegate */ "8bzH");
/* empty/unused harmony star reexport *//* harmony import */ var _end_user_options__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./end-user-options */ "vnLA");
/* empty/unused harmony star reexport *//**
 * A simple SIP user implementation for web browsers.
 * @packageDocumentation
 */





/***/ }),

/***/ "h6ZN":
/*!**********************************!*\
  !*** ./src/app/effects/index.ts ***!
  \**********************************/
/*! exports provided: effects */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "effects", function() { return effects; });
/* harmony import */ var _pbxcontrol_effects__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./pbxcontrol.effects */ "0ZBP");

const effects = [_pbxcontrol_effects__WEBPACK_IMPORTED_MODULE_0__["PbxControlEffects"]];


/***/ }),

/***/ "hOYA":
/*!*************************************************************!*\
  !*** ./src/app/components/line-info/line-info.component.ts ***!
  \*************************************************************/
/*! exports provided: LineInfoComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LineInfoComponent", function() { return LineInfoComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../utilities/ui-utils */ "vQMo");
/* harmony import */ var _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/material/progress-bar */ "bv9b");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/common */ "ofXK");
/* harmony import */ var _angular_material_radio__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @angular/material/radio */ "QibW");
/* harmony import */ var _angular_forms__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @angular/forms */ "3Pt+");
/* harmony import */ var ng_click_outside__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ng-click-outside */ "Hicy");
/* harmony import */ var _angular_material_slider__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! @angular/material/slider */ "5RNC");









function LineInfoComponent_div_11_Template(rf, ctx) { if (rf & 1) {
    const _r2 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 17);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 18);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("clickOutside", function LineInfoComponent_div_11_Template_div_clickOutside_1_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r1 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r1.onClickOutsideReceiver($event); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div", 19);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "mat-slider", 20);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("ngModelChange", function LineInfoComponent_div_11_Template_mat_slider_ngModelChange_3_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r3 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r3.receiverVolume = $event; })("change", function LineInfoComponent_div_11_Template_mat_slider_change_3_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r2); const ctx_r4 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r4.onChangeReceiverVolume(); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const ctx_r0 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngModel", ctx_r0.receiverVolume);
} }
class LineInfoComponent {
    constructor() {
        this.receiverCtrlToggle = false;
        this.receiverVolume = 100;
        this.micLiveMeter = 100;
        this.receiverLiveMeter = 100;
        this.changeLine = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.changeReceiverVolume = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
    }
    ngOnInit() { }
    ngAfterViewInit() {
        const receiverSpan = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getSpan"])(`receiver-control`);
        receiverSpan.addEventListener(`click`, () => {
            this.receiverCtrlToggle = !this.receiverCtrlToggle;
        });
    }
    onClickOutsideReceiver(e) {
        const targetClass = e.target.className;
        if (targetClass !== `fas fa-headset`) {
            this.receiverCtrlToggle = false;
        }
    }
    onChangeReceiverVolume() {
        const volume = Math.round(this.receiverVolume) / 100;
        this.changeReceiverVolume.emit(parseFloat(volume.toFixed(2)));
    }
    onChangeLine() {
        this.changeLine.emit(this.selectLine);
    }
}
LineInfoComponent.ɵfac = function LineInfoComponent_Factory(t) { return new (t || LineInfoComponent)(); };
LineInfoComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: LineInfoComponent, selectors: [["app-line-info"]], inputs: { micMeter: "micMeter", receiverMeter: "receiverMeter", selectLine: "selectLine", lineStatusOne: "lineStatusOne", lineStatusTwo: "lineStatusTwo" }, outputs: { changeLine: "changeLine", changeReceiverVolume: "changeReceiverVolume" }, decls: 24, vars: 6, consts: [[1, "audio-panel"], [1, "mic-panel"], [1, "mic-meter"], [3, "value"], ["id", "mic-control", 1, "mic-control"], [1, "fas", "fa-microphone"], [1, "receiver-panel"], [1, "receiver-meter"], ["id", "receiver-control", 1, "receiver-control"], [1, "fas", "fa-headset"], ["class", " row receiver-slider-pad", 4, "ngIf"], [1, "line-panel"], [3, "ngModel", "ngModelChange"], ["value", "1"], ["type", "text", "placeholder", "CallerID Info", "id", "callerid_line1", "disabled", "", 3, "value"], ["value", "2"], ["type", "text", "placeholder", "CallerID Info", "id", "callerid_line2", "disabled", "", 3, "value"], [1, "row", "receiver-slider-pad"], [1, "slider-group", 3, "clickOutside"], [1, "row"], ["thumbLabel", "", "min", "0", "max", "100", "vertical", "", 1, "receiver-ctrl", 3, "ngModel", "ngModelChange", "change"]], template: function LineInfoComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "div", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](3, "mat-progress-bar", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "span", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](5, "i", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "div", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "div", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](8, "mat-progress-bar", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](9, "span", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](10, "i", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](11, LineInfoComponent_div_11_Template, 4, 1, "div", 10);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](12, "div", 11);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](13, "mat-radio-group", 12);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("ngModelChange", function LineInfoComponent_Template_mat_radio_group_ngModelChange_13_listener($event) { return ctx.selectLine = $event; })("ngModelChange", function LineInfoComponent_Template_mat_radio_group_ngModelChange_13_listener() { return ctx.onChangeLine(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](14, "div");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](15, "mat-radio-button", 13);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](16, "span");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](17, "Line 1:");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](18, "input", 14);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](19, "div");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](20, "mat-radio-button", 15);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](21, "span");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](22, "Line 2:");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](23, "input", 16);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("value", ctx.micMeter);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("value", ctx.receiverMeter);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", ctx.receiverCtrlToggle);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngModel", ctx.selectLine);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("value", ctx.lineStatusOne);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("value", ctx.lineStatusTwo);
    } }, directives: [_angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_2__["MatProgressBar"], _angular_common__WEBPACK_IMPORTED_MODULE_3__["NgIf"], _angular_material_radio__WEBPACK_IMPORTED_MODULE_4__["MatRadioGroup"], _angular_forms__WEBPACK_IMPORTED_MODULE_5__["NgControlStatus"], _angular_forms__WEBPACK_IMPORTED_MODULE_5__["NgModel"], _angular_material_radio__WEBPACK_IMPORTED_MODULE_4__["MatRadioButton"], ng_click_outside__WEBPACK_IMPORTED_MODULE_6__["ClickOutsideDirective"], _angular_material_slider__WEBPACK_IMPORTED_MODULE_7__["MatSlider"]], styles: [".audio-panel[_ngcontent-%COMP%] {\n  padding: 14px 0px 2px 0px;\n  color: #ffffff;\n  font-size: 1rem;\n  display: inline-block;\n  margin-right: 15px;\n}\n.audio-panel[_ngcontent-%COMP%]   .mic-panel[_ngcontent-%COMP%] {\n  padding: 0px 2px;\n  position: relative;\n  display: inline-block;\n}\n.audio-panel[_ngcontent-%COMP%]   .mic-panel[_ngcontent-%COMP%]   .mic-control[_ngcontent-%COMP%] {\n  margin: 0px 5px;\n}\n.audio-panel[_ngcontent-%COMP%]   .mic-panel[_ngcontent-%COMP%]   .mic-slider-pad[_ngcontent-%COMP%] {\n  margin: 0px 0px;\n  position: absolute;\n  z-index: 9999;\n  top: 28px;\n  left: -4px;\n  background-color: transparent;\n}\n.audio-panel[_ngcontent-%COMP%]   .receiver-panel[_ngcontent-%COMP%] {\n  padding: 0px 2px;\n  position: relative;\n  display: inline-block;\n}\n.audio-panel[_ngcontent-%COMP%]   .receiver-panel[_ngcontent-%COMP%]   .receiver-control[_ngcontent-%COMP%] {\n  margin: 0px 5px;\n}\n.audio-panel[_ngcontent-%COMP%]   .receiver-panel[_ngcontent-%COMP%]   .receiver-slider-pad[_ngcontent-%COMP%] {\n  margin: 0px 0px;\n  position: absolute;\n  z-index: 9999;\n  top: 28px;\n  left: -16px;\n  background-color: transparent;\n}\n.line-panel[_ngcontent-%COMP%] {\n  font-size: 0.6rem;\n  display: inline-block;\n}\n.line-panel[_ngcontent-%COMP%]   span[_ngcontent-%COMP%] {\n  color: #ffffff;\n  margin-left: 5px;\n  margin-right: 10px;\n}\n[_nghost-%COMP%]     .slider-group {\n  padding: 5px 5px;\n  align-items: center;\n  background-color: #1d1d1d;\n}\n[_nghost-%COMP%]     .slider-group .mat-slider-track-background {\n  background-color: #ffffff;\n}\n[_nghost-%COMP%]     .slider-group .mic-ctrl .mat-slider-thumb {\n  background-color: #ff4081;\n}\n[_nghost-%COMP%]     .slider-group .mic-ctrl .mat-slider-thumb-label {\n  background-color: #ff4081;\n}\n[_nghost-%COMP%]     .slider-group .mic-ctrl .mat-slider-track-fill {\n  background-color: #ff4081;\n}\n[_nghost-%COMP%]     .slider-group .receiver-ctrl .mat-slider-thumb {\n  background-color: #6bb04c;\n}\n[_nghost-%COMP%]     .slider-group .receiver-ctrl .mat-slider-thumb-label {\n  background-color: #6bb04c;\n}\n[_nghost-%COMP%]     .slider-group .receiver-ctrl .mat-slider-track-fill {\n  background-color: #6bb04c;\n}\n[_nghost-%COMP%]     .mic-meter {\n  position: absolute;\n  top: -6px;\n  left: 3px;\n}\n[_nghost-%COMP%]     .mic-meter .mat-progress-bar {\n  width: 20px;\n  height: 2px;\n}\n[_nghost-%COMP%]     .mic-meter .mat-progress-bar .mat-progress-bar-buffer {\n  background-color: #1d1d1d;\n}\n[_nghost-%COMP%]     .mic-meter .mat-progress-bar .mat-progress-bar-fill::after {\n  background-color: #ff4081;\n}\n[_nghost-%COMP%]     .receiver-meter {\n  position: absolute;\n  top: -6px;\n  left: 5px;\n}\n[_nghost-%COMP%]     .receiver-meter .mat-progress-bar {\n  width: 20px;\n  height: 2px;\n}\n[_nghost-%COMP%]     .receiver-meter .mat-progress-bar .mat-progress-bar-buffer {\n  background-color: #1d1d1d;\n}\n[_nghost-%COMP%]     .receiver-meter .mat-progress-bar .mat-progress-bar-fill::after {\n  background-color: #6bb04c;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxsaW5lLWluZm8uY29tcG9uZW50LnNjc3MiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDRSx5QkFBQTtFQUNBLGNBQUE7RUFDQSxlQUFBO0VBQ0EscUJBQUE7RUFDQSxrQkFBQTtBQUNGO0FBQ0U7RUFDRSxnQkFBQTtFQUNBLGtCQUFBO0VBQ0EscUJBQUE7QUFDSjtBQUNJO0VBQ0UsZUFBQTtBQUNOO0FBRUk7RUFDRSxlQUFBO0VBQ0Esa0JBQUE7RUFDQSxhQUFBO0VBQ0EsU0FBQTtFQUNBLFVBQUE7RUFDQSw2QkFBQTtBQUFOO0FBSUU7RUFDRSxnQkFBQTtFQUNBLGtCQUFBO0VBQ0EscUJBQUE7QUFGSjtBQUlJO0VBQ0UsZUFBQTtBQUZOO0FBS0k7RUFDRSxlQUFBO0VBQ0Esa0JBQUE7RUFDQSxhQUFBO0VBQ0EsU0FBQTtFQUNBLFdBQUE7RUFDQSw2QkFBQTtBQUhOO0FBUUE7RUFDRSxpQkFBQTtFQUNBLHFCQUFBO0FBTEY7QUFPRTtFQUNFLGNBQUE7RUFDQSxnQkFBQTtFQUNBLGtCQUFBO0FBTEo7QUFTQTtFQUNFLGdCQUFBO0VBQ0EsbUJBQUE7RUFDQSx5QkFBQTtBQU5GO0FBUUU7RUFDRSx5QkFBQTtBQU5KO0FBVUk7RUFDRSx5QkFBQTtBQVJOO0FBVUk7RUFDRSx5QkFBQTtBQVJOO0FBVUk7RUFDRSx5QkFBQTtBQVJOO0FBYUk7RUFDRSx5QkFBQTtBQVhOO0FBYUk7RUFDRSx5QkFBQTtBQVhOO0FBYUk7RUFDRSx5QkFBQTtBQVhOO0FBZ0JBO0VBQ0Usa0JBQUE7RUFDQSxTQUFBO0VBQ0EsU0FBQTtBQWJGO0FBZUU7RUFDRSxXQUFBO0VBQ0EsV0FBQTtBQWJKO0FBZUk7RUFDRSx5QkFBQTtBQWJOO0FBZ0JJO0VBQ0UseUJBQUE7QUFkTjtBQW1CQTtFQUNFLGtCQUFBO0VBQ0EsU0FBQTtFQUNBLFNBQUE7QUFoQkY7QUFrQkU7RUFDRSxXQUFBO0VBQ0EsV0FBQTtBQWhCSjtBQWtCSTtFQUNFLHlCQUFBO0FBaEJOO0FBbUJJO0VBQ0UseUJBQUE7QUFqQk4iLCJmaWxlIjoibGluZS1pbmZvLmNvbXBvbmVudC5zY3NzIiwic291cmNlc0NvbnRlbnQiOlsiLmF1ZGlvLXBhbmVsIHtcclxuICBwYWRkaW5nOiAxNHB4IDBweCAycHggMHB4O1xyXG4gIGNvbG9yOiAjZmZmZmZmO1xyXG4gIGZvbnQtc2l6ZTogMXJlbTtcclxuICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XHJcbiAgbWFyZ2luLXJpZ2h0OiAxNXB4O1xyXG4gIFxyXG4gIC5taWMtcGFuZWwge1xyXG4gICAgcGFkZGluZzogMHB4IDJweDtcclxuICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcclxuXHJcbiAgICAubWljLWNvbnRyb2wge1xyXG4gICAgICBtYXJnaW46IDBweCA1cHg7XHJcbiAgICB9XHJcblxyXG4gICAgLm1pYy1zbGlkZXItcGFkIHtcclxuICAgICAgbWFyZ2luOiAwcHggMHB4O1xyXG4gICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgICAgIHotaW5kZXg6IDk5OTk7XHJcbiAgICAgIHRvcDogMjhweDtcclxuICAgICAgbGVmdDogLTRweDtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogdHJhbnNwYXJlbnQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAucmVjZWl2ZXItcGFuZWwge1xyXG4gICAgcGFkZGluZzogMHB4IDJweDtcclxuICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcclxuXHJcbiAgICAucmVjZWl2ZXItY29udHJvbCB7XHJcbiAgICAgIG1hcmdpbjogMHB4IDVweDtcclxuICAgIH1cclxuXHJcbiAgICAucmVjZWl2ZXItc2xpZGVyLXBhZCB7XHJcbiAgICAgIG1hcmdpbjogMHB4IDBweDtcclxuICAgICAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gICAgICB6LWluZGV4OiA5OTk5O1xyXG4gICAgICB0b3A6IDI4cHg7XHJcbiAgICAgIGxlZnQ6IC0xNnB4O1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB0cmFuc3BhcmVudDtcclxuICAgIH1cclxuICB9ICAgXHJcbn1cclxuXHJcbi5saW5lLXBhbmVsIHtcclxuICBmb250LXNpemU6IDAuNnJlbTtcclxuICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XHJcblxyXG4gIHNwYW4ge1xyXG4gICAgY29sb3I6ICNmZmZmZmY7XHJcbiAgICBtYXJnaW4tbGVmdDogNXB4O1xyXG4gICAgbWFyZ2luLXJpZ2h0OiAxMHB4O1xyXG4gIH1cclxufVxyXG5cclxuOmhvc3QgOjpuZy1kZWVwIC5zbGlkZXItZ3JvdXAge1xyXG4gIHBhZGRpbmc6IDVweCA1cHg7XHJcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICBiYWNrZ3JvdW5kLWNvbG9yOiAjMWQxZDFkO1xyXG5cclxuICAubWF0LXNsaWRlci10cmFjay1iYWNrZ3JvdW5kIHtcclxuICAgIGJhY2tncm91bmQtY29sb3I6ICNmZmZmZmY7XHJcbiAgfVxyXG5cclxuICAubWljLWN0cmwgIHtcclxuICAgIC5tYXQtc2xpZGVyLXRodW1iIHtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2ZmNDA4MTtcclxuICAgIH1cclxuICAgIC5tYXQtc2xpZGVyLXRodW1iLWxhYmVsIHtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2ZmNDA4MTtcclxuICAgIH1cclxuICAgIC5tYXQtc2xpZGVyLXRyYWNrLWZpbGwge1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmY0MDgxO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgLnJlY2VpdmVyLWN0cmwgIHtcclxuICAgIC5tYXQtc2xpZGVyLXRodW1iIHtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzZiYjA0YztcclxuICAgIH1cclxuICAgIC5tYXQtc2xpZGVyLXRodW1iLWxhYmVsIHtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzZiYjA0YztcclxuICAgIH1cclxuICAgIC5tYXQtc2xpZGVyLXRyYWNrLWZpbGwge1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjNmJiMDRjO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG5cclxuOmhvc3QgOjpuZy1kZWVwIC5taWMtbWV0ZXIge1xyXG4gIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICB0b3A6IC02cHg7XHJcbiAgbGVmdDogM3B4O1xyXG5cclxuICAubWF0LXByb2dyZXNzLWJhciB7XHJcbiAgICB3aWR0aDogMjBweDtcclxuICAgIGhlaWdodDogMnB4O1xyXG5cclxuICAgIC5tYXQtcHJvZ3Jlc3MtYmFyLWJ1ZmZlciB7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICMxZDFkMWQ7XHJcbiAgICB9XHJcblxyXG4gICAgLm1hdC1wcm9ncmVzcy1iYXItZmlsbDo6YWZ0ZXIge1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmY0MDgxO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG5cclxuOmhvc3QgOjpuZy1kZWVwIC5yZWNlaXZlci1tZXRlciB7XHJcbiAgcG9zaXRpb246IGFic29sdXRlO1xyXG4gIHRvcDogLTZweDtcclxuICBsZWZ0OiA1cHg7XHJcblxyXG4gIC5tYXQtcHJvZ3Jlc3MtYmFyIHtcclxuICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgaGVpZ2h0OiAycHg7XHJcblxyXG4gICAgLm1hdC1wcm9ncmVzcy1iYXItYnVmZmVyIHtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzFkMWQxZDtcclxuICAgIH1cclxuXHJcbiAgICAubWF0LXByb2dyZXNzLWJhci1maWxsOjphZnRlciB7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICM2YmIwNGM7XHJcbiAgICB9XHJcbiAgfVxyXG59Il19 */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](LineInfoComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-line-info',
                templateUrl: './line-info.component.html',
                styleUrls: ['./line-info.component.scss']
            }]
    }], function () { return []; }, { changeLine: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], changeReceiverVolume: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], micMeter: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], receiverMeter: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], selectLine: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], lineStatusOne: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], lineStatusTwo: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }] }); })();


/***/ }),

/***/ "hrvI":
/*!*************************************************************!*\
  !*** ./src/app/components/user-info/user-info.component.ts ***!
  \*************************************************************/
/*! exports provided: UserInfoComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "UserInfoComponent", function() { return UserInfoComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var src_app_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! src/app/utilities/ui-utils */ "vQMo");



class UserInfoComponent {
    constructor() {
        this.register = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.unregister = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
    }
    ngOnInit() { }
    onRegister() {
        let btnText = Object(src_app_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getButtonText"])(`register-btn`).toLowerCase();
        if (btnText === `register`) {
            this.register.emit();
        }
        else if (btnText === `unregister`) {
            this.unregister.emit();
        }
    }
}
UserInfoComponent.ɵfac = function UserInfoComponent_Factory(t) { return new (t || UserInfoComponent)(); };
UserInfoComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: UserInfoComponent, selectors: [["app-user-info"]], inputs: { callerId: "callerId", callStatus: "callStatus", registerStatus: "registerStatus" }, outputs: { register: "register", unregister: "unregister" }, decls: 13, vars: 2, consts: [[1, "row", "info-pad"], [1, "col-4", "logo"], ["href", "javascript:void(0)"], [1, "col-8", "caller-id"], [1, "col-8", "user-name"]], template: function UserInfoComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "a", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3, "CDYNE");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "div", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "span");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](6, "CallerID: ");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "span");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](9, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "div", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](11, "span");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](12);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.callerId);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](ctx.callStatus);
    } }, styles: [".info-pad[_ngcontent-%COMP%] {\n  font-size: 0.75rem;\n  position: relative;\n  justify-content: flex-start;\n}\n.info-pad[_ngcontent-%COMP%]   .logo[_ngcontent-%COMP%] {\n  padding: 6px 0px;\n  text-align: center;\n  font-size: 1.25rem;\n}\n.info-pad[_ngcontent-%COMP%]   .logo[_ngcontent-%COMP%]   a[_ngcontent-%COMP%] {\n  color: #ffffff;\n}\n.info-pad[_ngcontent-%COMP%]   .caller-id[_ngcontent-%COMP%] {\n  padding: 12px 8px;\n  color: #ffffff;\n}\n.info-pad[_ngcontent-%COMP%]   .user-name[_ngcontent-%COMP%] {\n  padding: 12px 10px;\n  color: #6bb04c;\n}\n.login-pad[_ngcontent-%COMP%] {\n  margin: 0px 0px;\n  width: 100%;\n  background-color: transparent;\n  font-size: 0.6rem;\n  justify-content: center;\n}\n.login-pad[_ngcontent-%COMP%]   .login-panel[_ngcontent-%COMP%] {\n  padding: 5px 5px;\n  align-items: center;\n  background-color: #1d1d1d;\n}\n.login-pad[_ngcontent-%COMP%]   .login-btn[_ngcontent-%COMP%] {\n  width: 80px;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFx1c2VyLWluZm8uY29tcG9uZW50LnNjc3MiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUE7RUFDRSxrQkFBQTtFQUNBLGtCQUFBO0VBQ0EsMkJBQUE7QUFDRjtBQUNFO0VBQ0UsZ0JBQUE7RUFDQSxrQkFBQTtFQUNBLGtCQUFBO0FBQ0o7QUFDSTtFQUNFLGNBQUE7QUFDTjtBQUdFO0VBQ0UsaUJBQUE7RUFDQSxjQUFBO0FBREo7QUFJRTtFQUNFLGtCQUFBO0VBQ0EsY0FBQTtBQUZKO0FBTUE7RUFDRSxlQUFBO0VBQ0EsV0FBQTtFQUNBLDZCQUFBO0VBQ0EsaUJBQUE7RUFDQSx1QkFBQTtBQUhGO0FBS0U7RUFDRSxnQkFBQTtFQUNBLG1CQUFBO0VBQ0EseUJBQUE7QUFISjtBQU1FO0VBQ0UsV0FBQTtBQUpKIiwiZmlsZSI6InVzZXItaW5mby5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbIi5pbmZvLXBhZCB7XHJcbiAgZm9udC1zaXplOiAwLjc1cmVtO1xyXG4gIHBvc2l0aW9uOiByZWxhdGl2ZTtcclxuICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtc3RhcnQ7XHJcbiAgXHJcbiAgLmxvZ28ge1xyXG4gICAgcGFkZGluZzogNnB4IDBweDtcclxuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcclxuICAgIGZvbnQtc2l6ZTogMS4yNXJlbTtcclxuXHJcbiAgICBhIHtcclxuICAgICAgY29sb3I6ICNmZmZmZmY7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICAuY2FsbGVyLWlkIHtcclxuICAgIHBhZGRpbmc6IDEycHggOHB4O1xyXG4gICAgY29sb3I6ICNmZmZmZmY7XHJcbiAgfVxyXG5cclxuICAudXNlci1uYW1lIHtcclxuICAgIHBhZGRpbmc6IDEycHggMTBweDtcclxuICAgIGNvbG9yOiAjNmJiMDRjO1xyXG4gIH1cclxufVxyXG5cclxuLmxvZ2luLXBhZCB7XHJcbiAgbWFyZ2luOiAwcHggMHB4O1xyXG4gIHdpZHRoOiAxMDAlO1xyXG4gIGJhY2tncm91bmQtY29sb3I6IHRyYW5zcGFyZW50O1xyXG4gIGZvbnQtc2l6ZTogMC42cmVtO1xyXG4gIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG5cclxuICAubG9naW4tcGFuZWwge1xyXG4gICAgcGFkZGluZzogNXB4IDVweDtcclxuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjMWQxZDFkO1xyXG4gIH1cclxuXHJcbiAgLmxvZ2luLWJ0biB7XHJcbiAgICB3aWR0aDogODBweDtcclxuICB9XHJcbn0iXX0= */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](UserInfoComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-user-info',
                templateUrl: './user-info.component.html',
                styleUrls: ['./user-info.component.scss']
            }]
    }], function () { return []; }, { register: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], unregister: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], callerId: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], callStatus: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }], registerStatus: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }] }); })();


/***/ }),

/***/ "kXkJ":
/*!***********************************************************!*\
  !*** ./src/app/components/dial-pad/dial-pad.component.ts ***!
  \***********************************************************/
/*! exports provided: DialPadComponent */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "DialPadComponent", function() { return DialPadComponent; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ../../utilities/ui-utils */ "vQMo");
/* harmony import */ var ng_click_outside__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ng-click-outside */ "Hicy");
/* harmony import */ var _angular_common__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/common */ "ofXK");





function DialPadComponent_button_9_Template(rf, ctx) { if (rf & 1) {
    const _r7 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "button", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function DialPadComponent_button_9_Template_button_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r7); const n_r5 = ctx.$implicit; const ctx_r6 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r6.clickNumber(n_r5); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const n_r5 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](n_r5);
} }
function DialPadComponent_button_11_Template(rf, ctx) { if (rf & 1) {
    const _r10 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "button", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function DialPadComponent_button_11_Template_button_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r10); const n_r8 = ctx.$implicit; const ctx_r9 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r9.clickNumber(n_r8); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const n_r8 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](n_r8);
} }
function DialPadComponent_button_13_Template(rf, ctx) { if (rf & 1) {
    const _r13 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "button", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function DialPadComponent_button_13_Template_button_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r13); const n_r11 = ctx.$implicit; const ctx_r12 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r12.clickNumber(n_r11); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const n_r11 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](n_r11);
} }
function DialPadComponent_button_15_Template(rf, ctx) { if (rf & 1) {
    const _r16 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "button", 10);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function DialPadComponent_button_15_Template_button_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r16); const n_r14 = ctx.$implicit; const ctx_r15 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r15.clickNumber(n_r14); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const n_r14 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](n_r14);
} }
function DialPadComponent_div_19_div_2_Template(rf, ctx) { if (rf & 1) {
    const _r20 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 15);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function DialPadComponent_div_19_div_2_Template_div_click_0_listener() { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r20); const item_r18 = ctx.$implicit; const ctx_r19 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](2); return ctx_r19.clickSearchList(item_r18.extension); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 16);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](2, "p");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "div", 17);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](5, "p", 18);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](6);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const item_r18 = ctx.$implicit;
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](3);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate2"]("", item_r18.firstName, " ", item_r18.lastName, "");
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngClass", item_r18.state);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](1);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtextInterpolate"](item_r18.extension);
} }
function DialPadComponent_div_19_Template(rf, ctx) { if (rf & 1) {
    const _r22 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵgetCurrentView"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 12);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "div", 13);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("clickOutside", function DialPadComponent_div_19_Template_div_clickOutside_1_listener($event) { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵrestoreView"](_r22); const ctx_r21 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"](); return ctx_r21.onClickOutsideSearch($event); });
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](2, DialPadComponent_div_19_div_2_Template, 7, 4, "div", 14);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
} if (rf & 2) {
    const ctx_r4 = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵnextContext"]();
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
    _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", ctx_r4.searchResult);
} }
const _c0 = function () { return ["1", "2", "3"]; };
const _c1 = function () { return ["4", "5", "6"]; };
const _c2 = function () { return ["7", "8", "9"]; };
const _c3 = function () { return ["*", "0", "#"]; };
class DialPadComponent {
    constructor() {
        this.numberBtnToggle = false;
        this.searchBtnToggle = false;
        this.searchResult = [];
        this.changeNumberEvent = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
        this.clickNumberEvent = new _angular_core__WEBPACK_IMPORTED_MODULE_0__["EventEmitter"]();
    }
    ngOnInit() { }
    ngAfterViewInit() {
        const numberBtn = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getButton"])(`number-toggle`);
        numberBtn.addEventListener(`click`, () => {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["setInputValue"])(`call-number`, ``);
            this.numberBtnToggle = !this.numberBtnToggle;
            this.searchBtnToggle = false;
        });
        const searchBtn = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getButton"])(`search-toggle`);
        searchBtn.addEventListener(`click`, () => {
            this.searchResult = this.phoneContacts;
            this.searchBtnToggle = !this.searchBtnToggle;
            this.numberBtnToggle = false;
        });
    }
    searchContact() {
        const searchWord = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getInputValue"])(`call-number`);
        this.changeNumberEvent.emit(searchWord);
        if (searchWord) {
            this.searchBtnToggle = true;
            this.numberBtnToggle = false;
            this.searchResult = this.phoneContacts.filter((ele, i, array) => {
                const eleStr = ele.extension + ele.firstName + ele.lastName;
                const arrayelement = eleStr.toLowerCase();
                return arrayelement.includes(searchWord);
            });
        }
        else {
            this.searchResult = [];
        }
    }
    clickSearchList(extension) {
        if (extension) {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["setInputValue"])(`call-number`, extension);
        }
        else {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["setInputValue"])(`call-number`, ``);
        }
        this.searchResult = [];
        this.changeNumberEvent.emit(extension);
    }
    clickNumber(toneNum) {
        if (toneNum === "clear") {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["delInputValue"])(`call-number`);
        }
        else {
            Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["addInputValue"])(`call-number`, toneNum);
            this.clickNumberEvent.emit(toneNum);
        }
        const value = Object(_utilities_ui_utils__WEBPACK_IMPORTED_MODULE_1__["getInputValue"])(`call-number`);
        this.changeNumberEvent.emit(value);
    }
    onClickOutsideNumber(e) {
        const targetClass = e.target.className;
        const targetId = e.target.id;
        if (targetClass !== `fas fa-bars` && targetId !== `number-toggle`) {
            this.numberBtnToggle = false;
        }
    }
    onClickOutsideSearch(e) {
        const targetClass = e.target.className;
        const targetId = e.target.id;
        if (targetClass !== `fas fa-search` && targetId !== `search-toggle`) {
            this.searchBtnToggle = false;
        }
    }
}
DialPadComponent.ɵfac = function DialPadComponent_Factory(t) { return new (t || DialPadComponent)(); };
DialPadComponent.ɵcmp = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineComponent"]({ type: DialPadComponent, selectors: [["app-dial-pad"]], inputs: { phoneContacts: "phoneContacts" }, outputs: { changeNumberEvent: "changeNumberEvent", clickNumberEvent: "clickNumberEvent" }, decls: 20, vars: 9, consts: [[1, "input-number"], ["id", "search-toggle"], [1, "fas", "fa-search"], ["type", "text", "id", "call-number", 3, "input"], ["id", "number-toggle"], [1, "fas", "fa-bars"], [1, "row", "number-pad"], [1, "number-group", 3, "clickOutside"], [1, "row"], ["class", " btn btn-fill btn-number", 3, "click", 4, "ngFor", "ngForOf"], [1, "btn", "btn-fill", "btn-number", 3, "click"], ["class", " row search-pad", 4, "ngIf"], [1, "row", "search-pad"], [1, "search-list", 3, "clickOutside"], ["class", " row", 3, "click", 4, "ngFor", "ngForOf"], [1, "row", 3, "click"], [1, "col-8"], [1, "col-4"], [3, "ngClass"]], template: function DialPadComponent_Template(rf, ctx) { if (rf & 1) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](0, "div", 0);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](1, "button", 1);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](2, "i", 2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](3, "input", 3);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("input", function DialPadComponent_Template_input_input_3_listener() { return ctx.searchContact(); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](4, "button", 4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelement"](5, "i", 5);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](6, "div", 6);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](7, "div", 7);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("clickOutside", function DialPadComponent_Template_div_clickOutside_7_listener($event) { return ctx.onClickOutsideNumber($event); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](8, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](9, DialPadComponent_button_9_Template, 2, 1, "button", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](10, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](11, DialPadComponent_button_11_Template, 2, 1, "button", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](12, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](13, DialPadComponent_button_13_Template, 2, 1, "button", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](14, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](15, DialPadComponent_button_15_Template, 2, 1, "button", 9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](16, "div", 8);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementStart"](17, "button", 10);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵlistener"]("click", function DialPadComponent_Template_button_click_17_listener() { return ctx.clickNumber("clear"); });
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtext"](18, "Clear");
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵelementEnd"]();
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵtemplate"](19, DialPadComponent_div_19_Template, 3, 1, "div", 11);
    } if (rf & 2) {
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](9);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction0"](5, _c0));
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction0"](6, _c1));
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction0"](7, _c2));
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](2);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngForOf", _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵpureFunction0"](8, _c3));
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵadvance"](4);
        _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵproperty"]("ngIf", ctx.searchResult.length > 0 && ctx.searchBtnToggle);
    } }, directives: [ng_click_outside__WEBPACK_IMPORTED_MODULE_2__["ClickOutsideDirective"], _angular_common__WEBPACK_IMPORTED_MODULE_3__["NgForOf"], _angular_common__WEBPACK_IMPORTED_MODULE_3__["NgIf"], _angular_common__WEBPACK_IMPORTED_MODULE_3__["NgClass"]], styles: [".input-number[_ngcontent-%COMP%] {\n  margin: 0px 10px;\n  padding: 10px 0px;\n}\n.input-number[_ngcontent-%COMP%]   input[_ngcontent-%COMP%] {\n  border: none;\n  background-color: #ffffff;\n  width: 100px;\n}\n.input-number[_ngcontent-%COMP%]   button[_ngcontent-%COMP%] {\n  border: none;\n  background-color: #ffffff;\n}\n.number-pad[_ngcontent-%COMP%] {\n  margin: 0px 0px;\n  width: 100%;\n  background-color: transparent;\n  justify-content: center;\n}\n.number-pad[_ngcontent-%COMP%]   .number-group[_ngcontent-%COMP%] {\n  padding: 5px 20px;\n  align-items: center;\n  background-color: #1d1d1d;\n}\n.number-pad[_ngcontent-%COMP%]   .btn-number[_ngcontent-%COMP%] {\n  background: #4a4a4a;\n  background-image: linear-gradient(to bottom left, #4a4a4a, #4a4a4a, #4a4a4a);\n  background-size: 210% 210%;\n  background-position: top right;\n  background-color: #4a4a4a;\n  transition: all 0.15s ease;\n  box-shadow: none;\n  color: #ffffff;\n  padding: 7px 14px;\n  margin: 3px 3px;\n}\n.search-pad[_ngcontent-%COMP%] {\n  margin: 0px 0px;\n  position: absolute;\n  z-index: 9999;\n  width: 100%;\n  top: 30px;\n  left: 10px;\n  background-color: transparent;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%] {\n  padding: 8px 20px;\n  background-color: #1d1d1d;\n  border: 2px solid #c5c5c5;\n  border-top: none;\n  width: 146px;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   .col-4[_ngcontent-%COMP%] {\n  padding: 0px 5px;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   p[_ngcontent-%COMP%] {\n  text-align: left;\n  color: #ffffff;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   p.Offline[_ngcontent-%COMP%] {\n  border-right: 4px solid grey;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   p.Idle[_ngcontent-%COMP%] {\n  border-right: 4px solid blue;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   p.Talk[_ngcontent-%COMP%] {\n  border-right: 4px solid green;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   p.Wrap[_ngcontent-%COMP%] {\n  border-right: 4px solid yellow;\n}\n.search-pad[_ngcontent-%COMP%]   .search-list[_ngcontent-%COMP%]   p.Dnd[_ngcontent-%COMP%] {\n  border-right: 4px solid red;\n}\n/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIi4uXFwuLlxcLi5cXC4uXFxkaWFsLXBhZC5jb21wb25lbnQuc2NzcyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQTtFQUNFLGdCQUFBO0VBQ0EsaUJBQUE7QUFDRjtBQUNFO0VBQ0UsWUFBQTtFQUNBLHlCQUFBO0VBQ0EsWUFBQTtBQUNKO0FBRUU7RUFDRSxZQUFBO0VBQ0EseUJBQUE7QUFBSjtBQUlBO0VBQ0UsZUFBQTtFQUNBLFdBQUE7RUFDQSw2QkFBQTtFQUNBLHVCQUFBO0FBREY7QUFHRTtFQUNFLGlCQUFBO0VBQ0EsbUJBQUE7RUFDQSx5QkFBQTtBQURKO0FBSUU7RUFDRSxtQkFBQTtFQUNBLDRFQUFBO0VBQ0EsMEJBQUE7RUFDQSw4QkFBQTtFQUNBLHlCQUFBO0VBQ0EsMEJBQUE7RUFDQSxnQkFBQTtFQUNBLGNBQUE7RUFDQSxpQkFBQTtFQUNBLGVBQUE7QUFGSjtBQU1BO0VBQ0UsZUFBQTtFQUNBLGtCQUFBO0VBQ0EsYUFBQTtFQUNBLFdBQUE7RUFDQSxTQUFBO0VBQ0EsVUFBQTtFQUNBLDZCQUFBO0FBSEY7QUFLRTtFQUNFLGlCQUFBO0VBQ0EseUJBQUE7RUFDQSx5QkFBQTtFQUNBLGdCQUFBO0VBQ0EsWUFBQTtBQUhKO0FBS0k7RUFDRSxnQkFBQTtBQUhOO0FBTUk7RUFDRSxnQkFBQTtFQUNBLGNBQUE7QUFKTjtBQU9JO0VBQ0UsNEJBQUE7QUFMTjtBQVFJO0VBQ0UsNEJBQUE7QUFOTjtBQVNJO0VBQ0UsNkJBQUE7QUFQTjtBQVVJO0VBQ0UsOEJBQUE7QUFSTjtBQVdJO0VBQ0UsMkJBQUE7QUFUTiIsImZpbGUiOiJkaWFsLXBhZC5jb21wb25lbnQuc2NzcyIsInNvdXJjZXNDb250ZW50IjpbIi5pbnB1dC1udW1iZXIge1xyXG4gIG1hcmdpbjogMHB4IDEwcHg7XHJcbiAgcGFkZGluZzogMTBweCAwcHg7XHJcblxyXG4gIGlucHV0IHtcclxuICAgIGJvcmRlcjogbm9uZTtcclxuICAgIGJhY2tncm91bmQtY29sb3I6ICNmZmZmZmY7XHJcbiAgICB3aWR0aDogMTAwcHg7XHJcbiAgfVxyXG5cclxuICBidXR0b24ge1xyXG4gICAgYm9yZGVyOiBub25lO1xyXG4gICAgYmFja2dyb3VuZC1jb2xvcjogI2ZmZmZmZjtcclxuICB9XHJcbn1cclxuICBcclxuLm51bWJlci1wYWQge1xyXG4gIG1hcmdpbjogMHB4IDBweDtcclxuICB3aWR0aDogMTAwJTtcclxuICBiYWNrZ3JvdW5kLWNvbG9yOiB0cmFuc3BhcmVudDtcclxuICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuXHJcbiAgLm51bWJlci1ncm91cCB7XHJcbiAgICBwYWRkaW5nOiA1cHggMjBweDtcclxuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjMWQxZDFkO1xyXG4gIH1cclxuXHJcbiAgLmJ0bi1udW1iZXIge1xyXG4gICAgYmFja2dyb3VuZDogIzRhNGE0YTtcclxuICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCh0byBib3R0b20gbGVmdCwgIzRhNGE0YSwgIzRhNGE0YSwgIzRhNGE0YSk7XHJcbiAgICBiYWNrZ3JvdW5kLXNpemU6IDIxMCUgMjEwJTtcclxuICAgIGJhY2tncm91bmQtcG9zaXRpb246IHRvcCByaWdodDtcclxuICAgIGJhY2tncm91bmQtY29sb3I6ICM0YTRhNGE7XHJcbiAgICB0cmFuc2l0aW9uOiBhbGwgMC4xNXMgZWFzZTtcclxuICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICBjb2xvcjogI2ZmZmZmZjtcclxuICAgIHBhZGRpbmc6IDdweCAxNHB4O1xyXG4gICAgbWFyZ2luOiAzcHggM3B4O1xyXG4gIH1cclxufVxyXG5cclxuLnNlYXJjaC1wYWQge1xyXG4gIG1hcmdpbjogMHB4IDBweDtcclxuICBwb3NpdGlvbjogYWJzb2x1dGU7XHJcbiAgei1pbmRleDogOTk5OTtcclxuICB3aWR0aDogMTAwJTtcclxuICB0b3A6IDMwcHg7XHJcbiAgbGVmdDogMTBweDtcclxuICBiYWNrZ3JvdW5kLWNvbG9yOiB0cmFuc3BhcmVudDtcclxuXHJcbiAgLnNlYXJjaC1saXN0IHtcclxuICAgIHBhZGRpbmc6IDhweCAyMHB4O1xyXG4gICAgYmFja2dyb3VuZC1jb2xvcjogIzFkMWQxZDtcclxuICAgIGJvcmRlcjogMnB4IHNvbGlkICNjNWM1YzU7XHJcbiAgICBib3JkZXItdG9wOiBub25lO1xyXG4gICAgd2lkdGg6IDE0NnB4O1xyXG5cclxuICAgIC5jb2wtNCB7XHJcbiAgICAgIHBhZGRpbmc6IDBweCA1cHg7XHJcbiAgICB9XHJcblxyXG4gICAgcCB7XHJcbiAgICAgIHRleHQtYWxpZ246IGxlZnQ7XHJcbiAgICAgIGNvbG9yOiAjZmZmZmZmO1xyXG4gICAgfVxyXG5cclxuICAgIHAuT2ZmbGluZSB7XHJcbiAgICAgIGJvcmRlci1yaWdodDogNHB4IHNvbGlkIGdyZXk7XHJcbiAgICB9XHJcbiAgICBcclxuICAgIHAuSWRsZSB7XHJcbiAgICAgIGJvcmRlci1yaWdodDogNHB4IHNvbGlkIGJsdWU7XHJcbiAgICB9XHJcblxyXG4gICAgcC5UYWxrIHtcclxuICAgICAgYm9yZGVyLXJpZ2h0OiA0cHggc29saWQgZ3JlZW47XHJcbiAgICB9XHJcblxyXG4gICAgcC5XcmFwIHtcclxuICAgICAgYm9yZGVyLXJpZ2h0OiA0cHggc29saWQgeWVsbG93O1xyXG4gICAgfVxyXG5cclxuICAgIHAuRG5kIHtcclxuICAgICAgYm9yZGVyLXJpZ2h0OiA0cHggc29saWQgcmVkO1xyXG4gICAgfVxyXG4gIH1cclxufSJdfQ== */"] });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](DialPadComponent, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Component"],
        args: [{
                selector: 'app-dial-pad',
                templateUrl: './dial-pad.component.html',
                styleUrls: ['./dial-pad.component.scss']
            }]
    }], function () { return []; }, { changeNumberEvent: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], clickNumberEvent: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Output"]
        }], phoneContacts: [{
            type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Input"]
        }] }); })();


/***/ }),

/***/ "kqcc":
/*!*************************************************************!*\
  !*** ./src/app/utilities/platform/web/end-user/end-user.ts ***!
  \*************************************************************/
/*! exports provided: EndUser */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "EndUser", function() { return EndUser; });
/* harmony import */ var tslib__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! tslib */ "mrSG");
/* harmony import */ var sip_js__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! sip.js */ "KskH");
/* harmony import */ var sip_js_lib_platform_web_session_description_handler__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! sip.js/lib/platform/web/session-description-handler */ "13pk");
/* harmony import */ var _transport__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../transport */ "weIy");




/**
 * A simple SIP user class.
 * @remarks
 * While this class is completely functional for simple use cases, it is not intended
 * to provide an interface which is suitable for most (must less all) applications.
 * While this class has many limitations (for example, it only handles a single concurrent session),
 * it is, however, intended to serve as a simple example of using the SIP.js API.
 * @public
 */
class EndUser {
    /**
     * Constructs a new instance of the `EndUser` class.
     * @param server - SIP WebSocket Server URL.
     * @param options - Options bucket. See {@link EndUserOptions} for details.
     */
    constructor(server, options = {}) {
        this.attemptingReconnection = false;
        this.connectRequested = false;
        this.registerer = undefined;
        this.registerRequested = false;
        this.confTarget = undefined;
        this.lineSessions = [
            { target: undefined, session: undefined, held: false, muted: false },
            { target: undefined, session: undefined, held: false, muted: false },
            { target: undefined, session: undefined, held: false, muted: false },
            { target: undefined, session: undefined, held: false, muted: false }
        ];
        this._curLineNumber = 0;
        this._firstLineNumber = 0;
        this._secondLineNumber = 0;
        this.confTarget = sip_js__WEBPACK_IMPORTED_MODULE_1__["UserAgent"].makeURI(`sip:PBXHUBCONF@orfpbx3.cdyne.com`);
        // Delegate
        this.delegate = options.delegate;
        // Copy options
        this.options = Object.assign({}, options);
        // UserAgentOptions
        const userAgentOptions = Object.assign({}, options.userAgentOptions);
        // Transport
        if (!userAgentOptions.transportConstructor) {
            userAgentOptions.transportConstructor = _transport__WEBPACK_IMPORTED_MODULE_3__["Transport"];
        }
        // TransportOptions
        if (!userAgentOptions.transportOptions) {
            userAgentOptions.transportOptions = {
                server
            };
        }
        // URI
        if (!userAgentOptions.uri) {
            // If an AOR was provided, convert it to a URI
            if (options.aor) {
                const uri = sip_js__WEBPACK_IMPORTED_MODULE_1__["UserAgent"].makeURI(options.aor);
                if (!uri) {
                    throw new Error(`Failed to create valid URI from ${options.aor}`);
                }
                userAgentOptions.uri = uri;
            }
        }
        // UserAgent
        this.userAgent = new sip_js__WEBPACK_IMPORTED_MODULE_1__["UserAgent"](userAgentOptions);
        // UserAgent's delegate
        this.userAgent.delegate = {
            // Handle connection with server established
            onConnect: () => {
                this.logger.log(`[${this.id}] Connected`);
                if (this.delegate && this.delegate.onServerConnect) {
                    this.delegate.onServerConnect();
                }
                if (this.registerer && this.registerRequested) {
                    this.logger.log(`[${this.id}] Registering...`);
                    this.registerer.register().catch((e) => {
                        this.logger.error(`[${this.id}] Error occurred registering after connection with server was obtained.`);
                        this.logger.error(e.toString());
                    });
                }
            },
            // Handle connection with server lost
            onDisconnect: (error) => {
                this.logger.log(`[${this.id}] Disconnected`);
                if (this.delegate && this.delegate.onServerDisconnect) {
                    this.delegate.onServerDisconnect(error);
                }
                if (this.session) {
                    this.logger.log(`[${this.id}] Hanging up...`);
                    this.hangup() // cleanup hung calls
                        .catch((e) => {
                        this.logger.error(`[${this.id}] Error occurred hanging up call after connection with server was lost.`);
                        this.logger.error(e.toString());
                    });
                }
                if (this.registerer) {
                    this.logger.log(`[${this.id}] Unregistering...`);
                    this.registerer
                        .unregister() // cleanup invalid registrations
                        .catch((e) => {
                        this.logger.error(`[${this.id}] Error occurred unregistering after connection with server was lost.`);
                        this.logger.error(e.toString());
                    });
                }
            },
            // Handle incoming invitations
            onInvite: (invitation) => {
                this.logger.log(`[${this.id}] Received INVITE`);
                // Guard against a pre-existing session. This implementation only supports one session at a time.
                // However an incoming INVITE request may be received at any time and/or while in the process
                // of sending an outgoing INVITE request. So we reject any incoming INVITE in those cases.
                if (this.session) {
                    const line = this.getLine(this.curLineNumber == 0 ? 1 : 0);
                    if (line.session) {
                        this.logger.warn(`[${this.id}] Session already in progress, rejecting INVITE...`);
                        invitation
                            .reject()
                            .then(() => {
                            this.logger.log(`[${this.id}] Rejected INVITE`);
                        })
                            .catch((error) => {
                            this.logger.error(`[${this.id}] Failed to reject INVITE`);
                            this.logger.error(error.toString());
                        });
                        return;
                    }
                    this.curLineNumber = this.curLineNumber == 0 ? 1 : 0;
                    if (this.delegate && this.delegate.onLineChanged) {
                        this.delegate.onLineChanged();
                    }
                }
                // Use our configured constraints as options for any Inviter created as result of a REFER
                const referralInviterOptions = {
                    sessionDescriptionHandlerOptions: { constraints: this.constraints }
                };
                // Initialize our session
                this.initSession(invitation, referralInviterOptions);
                const uri = this.session.remoteIdentity.uri;
                const displayName = this.session.remoteIdentity.displayName;
                let autoAnswer = false;
                const headers = invitation.request.headers;
                if (headers['Call-Info'] !== undefined) {
                    const callInfo = headers['Call-Info'];
                    const callInfoData = callInfo[0].raw;
                    if (callInfoData.indexOf(`answer-after=0`) > -1) {
                        autoAnswer = true;
                    }
                }
                // Delegate
                if (this.delegate && this.delegate.onCallReceived) {
                    this.delegate.onCallReceived(displayName, uri.user, autoAnswer);
                }
                else {
                    this.logger.warn(`[${this.id}] No handler available, rejecting INVITE...`);
                    invitation
                        .reject()
                        .then(() => {
                        this.logger.log(`[${this.id}] Rejected INVITE`);
                    })
                        .catch((error) => {
                        this.logger.error(`[${this.id}] Failed to reject INVITE`);
                        this.logger.error(error.toString());
                    });
                }
            },
            // Handle incoming messages
            onMessage: (message) => {
                message.accept().then(() => {
                    const uri = message.request.from.uri;
                    const fromUser = uri.user;
                    if (this.delegate && this.delegate.onMessageReceived) {
                        this.delegate.onMessageReceived(fromUser, message.request.body);
                    }
                });
            }
        };
        // Use the SIP.js logger
        this.logger = this.userAgent.getLogger(`sip.EndUser`);
        // Monitor network connectivity and attempt reconnection when we come online
        window.addEventListener(`online`, () => {
            this.logger.log(`[${this.id}] Online`);
            this.attemptReconnection();
        });
    }
    /**
     * Instance identifier.
     * @internal
     */
    get id() {
        return (this.options.userAgentOptions && this.options.userAgentOptions.displayName) || `Anonymous`;
    }
    /** The local media stream. Undefined if call not answered. */
    get localMediaStream() {
        const sdh = this.session ? this.session.sessionDescriptionHandler : undefined;
        if (!sdh) {
            return undefined;
        }
        if (!(sdh instanceof sip_js_lib_platform_web_session_description_handler__WEBPACK_IMPORTED_MODULE_2__["SessionDescriptionHandler"])) {
            throw new Error(`Session description handler not instance of web SessionDescriptionHandler`);
        }
        return sdh.localMediaStream;
    }
    /** The remote media stream. Undefined if call not answered. */
    get remoteMediaStream() {
        const sdh = this.session ? this.session.sessionDescriptionHandler : undefined;
        if (!sdh) {
            return undefined;
        }
        if (!(sdh instanceof sip_js_lib_platform_web_session_description_handler__WEBPACK_IMPORTED_MODULE_2__["SessionDescriptionHandler"])) {
            throw new Error(`Session description handler not instance of web SessionDescriptionHandler`);
        }
        return sdh.remoteMediaStream;
    }
    /**
     * The local audio track, if available.
     * @deprecated Use localMediaStream and get track from the stream.
     */
    get localAudioTrack() {
        var _a;
        return (_a = this.localMediaStream) === null || _a === void 0 ? void 0 : _a.getTracks().find((track) => track.kind === `audio`);
    }
    /**
     * The local video track, if available.
     * @deprecated Use localMediaStream and get track from the stream.
     */
    get localVideoTrack() {
        var _a;
        return (_a = this.localMediaStream) === null || _a === void 0 ? void 0 : _a.getTracks().find((track) => track.kind === `video`);
    }
    /**
     * The remote audio track, if available.
     * @deprecated Use remoteMediaStream and get track from the stream.
     */
    get remoteAudioTrack() {
        var _a;
        return (_a = this.remoteMediaStream) === null || _a === void 0 ? void 0 : _a.getTracks().find((track) => track.kind === `audio`);
    }
    /**
     * The remote video track, if available.
     * @deprecated Use remoteMediaStream and get track from the stream.
     */
    get remoteVideoTrack() {
        var _a;
        return (_a = this.remoteMediaStream) === null || _a === void 0 ? void 0 : _a.getTracks().find((track) => track.kind === `video`);
    }
    /**
     * Connect.
     * @remarks
     * Start the UserAgent's WebSocket Transport.
     */
    connect() {
        this.logger.log(`[${this.id}] Connecting UserAgent...`);
        this.connectRequested = true;
        if (this.userAgent.state !== sip_js__WEBPACK_IMPORTED_MODULE_1__["UserAgentState"].Started) {
            return this.userAgent.start();
        }
        return this.userAgent.reconnect();
    }
    /**
     * Disconnect.
     * @remarks
     * Stop the UserAgent's WebSocket Transport.
     */
    disconnect() {
        this.logger.log(`[${this.id}] Disconnecting UserAgent...`);
        this.connectRequested = false;
        return this.userAgent.stop();
    }
    /**
     * Return true if connected.
     */
    isConnected() {
        return this.userAgent.isConnected();
    }
    /**
     * Start receiving incoming calls.
     * @remarks
     * Send a REGISTER request for the UserAgent's AOR.
     * Resolves when the REGISTER request is sent, otherwise rejects.
     */
    register(registererOptions, registererRegisterOptions) {
        this.logger.log(`[${this.id}] Registering UserAgent...`);
        this.registerRequested = true;
        if (!this.registerer) {
            this.registerer = new sip_js__WEBPACK_IMPORTED_MODULE_1__["Registerer"](this.userAgent, registererOptions);
            this.registerer.stateChange.addListener((state) => {
                switch (state) {
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["RegistererState"].Initial:
                        break;
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["RegistererState"].Registered:
                        if (this.delegate && this.delegate.onRegistered) {
                            this.delegate.onRegistered();
                        }
                        break;
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["RegistererState"].Unregistered:
                        if (this.delegate && this.delegate.onUnregistered) {
                            this.delegate.onUnregistered();
                        }
                        break;
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["RegistererState"].Terminated:
                        this.registerer = undefined;
                        break;
                    default:
                        throw new Error(`Unknown registerer state.`);
                }
            });
        }
        return this.registerer.register(registererRegisterOptions).then(() => {
            return;
        });
    }
    /**
     * Stop receiving incoming calls.
     * @remarks
     * Send an un-REGISTER request for the UserAgent's AOR.
     * Resolves when the un-REGISTER request is sent, otherwise rejects.
     */
    unregister(registererUnregisterOptions) {
        this.logger.log(`[${this.id}] Unregistering UserAgent...`);
        this.registerRequested = false;
        if (!this.registerer) {
            return Promise.resolve();
        }
        return this.registerer.unregister(registererUnregisterOptions).then(() => {
            return;
        });
    }
    /**
     * Make an outgoing call.
     * @remarks
     * Send an INVITE request to create a new Session.
     * Resolves when the INVITE request is sent, otherwise rejects.
     * Use `onCallAnswered` delegate method to determine if Session is established.
     * @param destination - The target destination to call. A SIP address to send the INVITE to.
     * @param inviterOptions - Optional options for Inviter constructor.
     * @param inviterInviteOptions - Optional options for Inviter.invite().
     */
    call(destination, inviterOptions, inviterInviteOptions) {
        this.logger.log(`[${this.id}] Beginning Session...`);
        if (this.session) {
            return Promise.reject(new Error(`Session already exists.`));
        }
        const target = sip_js__WEBPACK_IMPORTED_MODULE_1__["UserAgent"].makeURI(destination);
        if (!target) {
            return Promise.reject(new Error(`Failed to create a valid URI from "${destination}"`));
        }
        let line = this.getLine(this.curLineNumber);
        line.target = target;
        // Use our configured constraints as InviterOptions if none provided
        if (!inviterOptions) {
            inviterOptions = {};
        }
        if (!inviterOptions.sessionDescriptionHandlerOptions) {
            inviterOptions.sessionDescriptionHandlerOptions = {};
        }
        if (!inviterOptions.sessionDescriptionHandlerOptions.constraints) {
            inviterOptions.sessionDescriptionHandlerOptions.constraints = this.constraints;
        }
        // Create a new Inviter for the outgoing Session
        const inviter = new sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"](this.userAgent, target, inviterOptions);
        // Send INVITE
        return this.sendInvite(inviter, inviterOptions, inviterInviteOptions).then(() => {
            return;
        });
    }
    /**
     * Hangup a call.
     * @remarks
     * Send a BYE request, CANCEL request or reject response to end the current Session.
     * Resolves when the request/response is sent, otherwise rejects.
     * Use `onCallTerminated` delegate method to determine if and when call is ended.
     */
    hangup() {
        this.logger.log(`[${this.id}] Hangup...`);
        return this.terminate();
    }
    /**
     * Answer an incoming call.
     * @remarks
     * Accept an incoming INVITE request creating a new Session.
     * Resolves with the response is sent, otherwise rejects.
     * Use `onCallAnswered` delegate method to determine if and when call is established.
     * @param invitationAcceptOptions - Optional options for Inviter.accept().
     */
    answer(invitationAcceptOptions) {
        this.logger.log(`[${this.id}] Accepting Invitation...`);
        if (!this.session) {
            return Promise.reject(new Error(`Session does not exist.`));
        }
        if (!(this.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Invitation"])) {
            return Promise.reject(new Error(`Session not instance of Invitation.`));
        }
        // Use our configured constraints as InvitationAcceptOptions if none provided
        if (!invitationAcceptOptions) {
            invitationAcceptOptions = {};
        }
        if (!invitationAcceptOptions.sessionDescriptionHandlerOptions) {
            invitationAcceptOptions.sessionDescriptionHandlerOptions = {};
        }
        if (!invitationAcceptOptions.sessionDescriptionHandlerOptions.constraints) {
            invitationAcceptOptions.sessionDescriptionHandlerOptions.constraints = this.constraints;
        }
        return this.session.accept(invitationAcceptOptions);
    }
    /**
     * Decline an incoming call.
     * @remarks
     * Reject an incoming INVITE request.
     * Resolves with the response is sent, otherwise rejects.
     * Use `onCallTerminated` delegate method to determine if and when call is ended.
     */
    decline() {
        this.logger.log(`[${this.id}] rejecting Invitation...`);
        if (!this.session) {
            return Promise.reject(new Error(`Session does not exist.`));
        }
        if (!(this.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Invitation"])) {
            return Promise.reject(new Error(`Session not instance of Invitation.`));
        }
        return this.session.reject();
    }
    /**
     * Hold call
     * @remarks
     * Send a re-INVITE with new offer indicating "hold".
     * Resolves when the re-INVITE request is sent, otherwise rejects.
     * Use `onCallHold` delegate method to determine if request is accepted or rejected.
     * See: https://tools.ietf.org/html/rfc6337
     */
    hold() {
        this.logger.log(`[${this.id}] holding session...`);
        return this.setLineHold(true, this.curLineNumber);
    }
    /**
     * Unhold call.
     * @remarks
     * Send a re-INVITE with new offer indicating "unhold".
     * Resolves when the re-INVITE request is sent, otherwise rejects.
     * Use `onCallHold` delegate method to determine if request is accepted or rejected.
     * See: https://tools.ietf.org/html/rfc6337
     */
    unhold() {
        this.logger.log(`[${this.id}] unholding session...`);
        return this.setLineHold(false, this.curLineNumber);
    }
    /**
     * Hold state.
     * @remarks
     * True if session media is on hold.
     */
    isHeld() {
        const line = this.getLine(this.curLineNumber);
        return line.held;
    }
    /**
     * Mute call.
     * @remarks
     * Disable sender's media tracks.
     */
    mute() {
        this.logger.log(`[${this.id}] disabling media tracks...`);
        this.setLineMute(true, this.curLineNumber);
    }
    /**
     * Unmute call.
     * @remarks
     * Enable sender's media tracks.
     */
    unmute() {
        this.logger.log(`[${this.id}] enabling media tracks...`);
        this.setLineMute(false, this.curLineNumber);
    }
    /**
     * Mute state.
     * @remarks
     * True if sender's media track is disabled.
     */
    isMuted() {
        const line = this.getLine(this.curLineNumber);
        return line.muted;
    }
    /**
     * Send DTMF.
     * @remarks
     * Send an INFO request with content type application/dtmf-relay.
     * @param tone - Tone to send.
     */
    sendDTMF(tone) {
        this.logger.log(`[${this.id}] sending DTMF...`);
        // Validate tone
        if (!/^[0-9A-D#*,]$/.exec(tone)) {
            return Promise.reject(new Error(`Invalid DTMF tone.`));
        }
        if (!this.session) {
            return Promise.reject(new Error(`Session does not exist.`));
        }
        this.logger.log(`[${this.id}] Sending DTMF tone: ${tone}`);
        const dtmf = tone;
        const duration = 2000;
        const body = {
            contentDisposition: `render`,
            contentType: `application/dtmf-relay`,
            content: `Signal=` + dtmf + `\r\nDuration=` + duration
        };
        const requestOptions = { body };
        return this.session.info({ requestOptions }).then(() => {
            return;
        });
    }
    /**
     * Send a message.
     * @remarks
     * Send a MESSAGE request.
     * @param destination - The target destination for the message. A SIP address to send the MESSAGE to.
     */
    message(destination, message) {
        this.logger.log(`[${this.id}] sending message...`);
        const target = sip_js__WEBPACK_IMPORTED_MODULE_1__["UserAgent"].makeURI(destination);
        if (!target) {
            return Promise.reject(new Error(`Failed to create a valid URI from "${destination}"`));
        }
        return new sip_js__WEBPACK_IMPORTED_MODULE_1__["Messager"](this.userAgent, target, message).message();
    }
    /** Media constraints. */
    get constraints() {
        var _a;
        let constraints = { audio: true, video: false }; // default to audio only calls
        if ((_a = this.options.media) === null || _a === void 0 ? void 0 : _a.constraints) {
            constraints = Object.assign({}, this.options.media.constraints);
        }
        return constraints;
    }
    /**
     * Attempt reconnection up to `maxReconnectionAttempts` times.
     * @param reconnectionAttempt - Current attempt number.
     */
    attemptReconnection(reconnectionAttempt = 1) {
        const reconnectionAttempts = this.options.reconnectionAttempts || 3;
        const reconnectionDelay = this.options.reconnectionDelay || 4;
        if (!this.connectRequested) {
            this.logger.log(`[${this.id}] Reconnection not currently desired`);
            return; // If intentionally disconnected, don't reconnect.
        }
        if (this.attemptingReconnection) {
            this.logger.log(`[${this.id}] Reconnection attempt already in progress`);
        }
        if (reconnectionAttempt > reconnectionAttempts) {
            this.logger.log(`[${this.id}] Reconnection maximum attempts reached`);
            return;
        }
        if (reconnectionAttempt === 1) {
            this.logger.log(`[${this.id}] Reconnection attempt ${reconnectionAttempt} of ${reconnectionAttempts} - trying`);
        }
        else {
            this.logger.log(`[${this.id}] Reconnection attempt ${reconnectionAttempt} of ${reconnectionAttempts} - trying in ${reconnectionDelay} seconds`);
        }
        this.attemptingReconnection = true;
        setTimeout(() => {
            if (!this.connectRequested) {
                this.logger.log(`[${this.id}] Reconnection attempt ${reconnectionAttempt} of ${reconnectionAttempts} - aborted`);
                this.attemptingReconnection = false;
                return; // If intentionally disconnected, don't reconnect.
            }
            this.userAgent
                .reconnect()
                .then(() => {
                this.logger.log(`[${this.id}] Reconnection attempt ${reconnectionAttempt} of ${reconnectionAttempts} - succeeded`);
                this.attemptingReconnection = false;
            })
                .catch((error) => {
                this.logger.log(`[${this.id}] Reconnection attempt ${reconnectionAttempt} of ${reconnectionAttempts} - failed`);
                this.logger.error(error.message);
                this.attemptingReconnection = false;
                this.attemptReconnection(++reconnectionAttempt);
            });
        }, reconnectionAttempt === 1 ? 0 : reconnectionDelay * 1000);
    }
    /** Helper function to remove media from html elements. */
    cleanupMedia() {
        if (this.options.media) {
            if (this.options.media.local1) {
                if (this.options.media.local1.video) {
                    this.options.media.local1.video.srcObject = null;
                    this.options.media.local1.video.pause();
                }
            }
            if (this.options.media.remote1) {
                if (this.options.media.remote1.audio) {
                    this.options.media.remote1.audio.srcObject = null;
                    this.options.media.remote1.audio.pause();
                }
                if (this.options.media.remote1.video) {
                    this.options.media.remote1.video.srcObject = null;
                    this.options.media.remote1.video.pause();
                }
            }
            if (this.options.media.local2) {
                if (this.options.media.local2.video) {
                    this.options.media.local2.video.srcObject = null;
                    this.options.media.local2.video.pause();
                }
            }
            if (this.options.media.remote2) {
                if (this.options.media.remote2.audio) {
                    this.options.media.remote2.audio.srcObject = null;
                    this.options.media.remote2.audio.pause();
                }
                if (this.options.media.remote2.video) {
                    this.options.media.remote2.video.srcObject = null;
                    this.options.media.remote2.video.pause();
                }
            }
        }
    }
    /** Helper function to enable/disable media tracks. */
    enableReceiverTracks(enable, lineNumber) {
        const line = this.getLine(lineNumber);
        const session = line.session;
        if (!session) {
            throw new Error(`Session does not exist.`);
        }
        const sessionDescriptionHandler = session.sessionDescriptionHandler;
        if (!(sessionDescriptionHandler instanceof sip_js_lib_platform_web_session_description_handler__WEBPACK_IMPORTED_MODULE_2__["SessionDescriptionHandler"])) {
            throw new Error(`Session's session description handler not instance of SessionDescriptionHandler.`);
        }
        const peerConnection = sessionDescriptionHandler.peerConnection;
        if (!peerConnection) {
            throw new Error(`Peer connection closed.`);
        }
        peerConnection.getReceivers().forEach((receiver) => {
            if (receiver.track) {
                receiver.track.enabled = enable;
            }
        });
    }
    /** Helper function to enable/disable media tracks. */
    enableSenderTracks(enable, lineNumber) {
        const line = this.getLine(lineNumber);
        const session = line.session;
        if (!session) {
            throw new Error(`Session does not exist.`);
        }
        const sessionDescriptionHandler = session.sessionDescriptionHandler;
        if (!(sessionDescriptionHandler instanceof sip_js_lib_platform_web_session_description_handler__WEBPACK_IMPORTED_MODULE_2__["SessionDescriptionHandler"])) {
            throw new Error(`Session's session description handler not instance of SessionDescriptionHandler.`);
        }
        const peerConnection = sessionDescriptionHandler.peerConnection;
        if (!peerConnection) {
            throw new Error(`Peer connection closed.`);
        }
        peerConnection.getSenders().forEach((sender) => {
            if (sender.track) {
                sender.track.enabled = enable;
            }
        });
    }
    /**
     * Setup session delegate and state change handler.
     * @param session - Session to setup
     * @param referralInviterOptions - Options for any Inviter created as result of a REFER.
     */
    initSession(session, referralInviterOptions) {
        // Set session
        this.session = session;
        // Call session created callback
        if (this.delegate && this.delegate.onCallCreated) {
            this.delegate.onCallCreated();
        }
        // Setup session state change handler
        this.session.stateChange.addListener((state) => {
            if (this.session !== session) {
                return; // if our session has changed, just return
            }
            this.logger.log(`[${this.id}] session state changed to ${state}`);
            switch (state) {
                case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Initial:
                    break;
                case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Establishing:
                    break;
                case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established:
                    this.setupLocalMedia();
                    this.setupRemoteMedia();
                    if (this.delegate && this.delegate.onCallAnswered) {
                        this.delegate.onCallAnswered();
                    }
                    if (this.curLineNumber > 1) {
                        const line = this.getLine(this.curLineNumber === 2 ? this.firstLineNumber : this.secondLineNumber);
                        line.session.refer(this.confTarget);
                        this.curLineNumber = this.curLineNumber === 2 ? this.secondLineNumber : this.firstLineNumber;
                    }
                    break;
                case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Terminating:
                // fall through
                case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Terminated:
                    this.session = undefined;
                    if (!this.isExistSession()) {
                        this.cleanupMedia();
                    }
                    if (this.delegate && this.delegate.onCallHangup) {
                        this.delegate.onCallHangup();
                    }
                    break;
                default:
                    throw new Error(`Unknown session state.`);
            }
        });
        // Setup delegate
        this.session.delegate = {
            onInfo: (info) => {
                var _a;
                // No delegate
                if (((_a = this.delegate) === null || _a === void 0 ? void 0 : _a.onCallDTMFReceived) === undefined) {
                    info.reject();
                    return;
                }
                // Invalid content type
                const contentType = info.request.getHeader(`content-type`);
                if (!contentType || !/^application\/dtmf-relay/i.exec(contentType)) {
                    info.reject();
                    return;
                }
                // Invalid body
                const body = info.request.body.split(`\r\n`, 2);
                if (body.length !== 2) {
                    info.reject();
                    return;
                }
                // Invalid tone
                let tone;
                const toneRegExp = /^(Signal\s*?=\s*?)([0-9A-D#*]{1})(\s)?.*/;
                if (toneRegExp.test(body[0])) {
                    tone = body[0].replace(toneRegExp, `$2`);
                }
                if (!tone) {
                    info.reject();
                    return;
                }
                // Invalid duration
                let duration;
                const durationRegExp = /^(Duration\s?=\s?)([0-9]{1,4})(\s)?.*/;
                if (durationRegExp.test(body[1])) {
                    duration = parseInt(body[1].replace(durationRegExp, `$2`), 10);
                }
                if (!duration) {
                    info.reject();
                    return;
                }
                info
                    .accept()
                    .then(() => {
                    if (this.delegate && this.delegate.onCallDTMFReceived) {
                        if (!tone || !duration) {
                            throw new Error(`Tone or duration undefined.`);
                        }
                        this.delegate.onCallDTMFReceived(tone, duration);
                    }
                })
                    .catch((error) => {
                    this.logger.error(error.message);
                });
            },
            onRefer: (referral) => {
                referral
                    .accept()
                    .then(() => this.sendInvite(referral.makeInviter(referralInviterOptions), referralInviterOptions))
                    .catch((error) => {
                    this.logger.error(error.message);
                });
            }
        };
    }
    /** Helper function to init send then send invite. */
    sendInvite(inviter, inviterOptions, inviterInviteOptions) {
        // Initialize our session
        this.initSession(inviter, inviterOptions);
        // Send the INVITE
        return inviter.invite(inviterInviteOptions).then(() => {
            this.logger.log(`[${this.id}] sent INVITE`);
        });
    }
    /** Helper function to attach local media to html elements. */
    setupLocalMedia() {
        var _a, _b, _c, _d;
        if (!this.session) {
            throw new Error(`Session does not exist.`);
        }
        let mediaElement;
        if (this.curLineNumber == 0) {
            mediaElement = (_b = (_a = this.options.media) === null || _a === void 0 ? void 0 : _a.local1) === null || _b === void 0 ? void 0 : _b.video;
        }
        else {
            mediaElement = (_d = (_c = this.options.media) === null || _c === void 0 ? void 0 : _c.local2) === null || _d === void 0 ? void 0 : _d.video;
        }
        if (mediaElement) {
            const localStream = this.localMediaStream;
            if (!localStream) {
                throw new Error(`Local media stream undefiend.`);
            }
            mediaElement.srcObject = localStream;
            mediaElement.volume = 0;
            mediaElement.play().catch((error) => {
                this.logger.error(`[${this.id}] Failed to play local media`);
                this.logger.error(error.message);
            });
        }
    }
    /** Helper function to attach remote media to html elements. */
    setupRemoteMedia() {
        var _a, _b, _c, _d, _e, _f, _g, _h;
        if (!this.session) {
            throw new Error(`Session does not exist.`);
        }
        let mediaElement;
        if (this.curLineNumber == 0) {
            mediaElement = ((_b = (_a = this.options.media) === null || _a === void 0 ? void 0 : _a.remote1) === null || _b === void 0 ? void 0 : _b.video) || ((_d = (_c = this.options.media) === null || _c === void 0 ? void 0 : _c.remote1) === null || _d === void 0 ? void 0 : _d.audio);
        }
        else {
            mediaElement = ((_f = (_e = this.options.media) === null || _e === void 0 ? void 0 : _e.remote2) === null || _f === void 0 ? void 0 : _f.video) || ((_h = (_g = this.options.media) === null || _g === void 0 ? void 0 : _g.remote2) === null || _h === void 0 ? void 0 : _h.audio);
        }
        if (mediaElement) {
            const remoteStream = this.remoteMediaStream;
            if (!remoteStream) {
                throw new Error(`Remote media stream undefiend.`);
            }
            mediaElement.autoplay = true; // Safari hack, because you cannot call .play() from a non user action
            mediaElement.srcObject = remoteStream;
            mediaElement.play().catch((error) => {
                this.logger.error(`[${this.id}] Failed to play remote media`);
                this.logger.error(error.message);
            });
            remoteStream.onaddtrack = () => {
                this.logger.log(`[${this.id}] Remote media onaddtrack`);
                mediaElement.load(); // Safari hack, as it doesn't work otheriwse
                mediaElement.play().catch((error) => {
                    this.logger.error(`[${this.id}] Failed to play remote media`);
                    this.logger.error(error.message);
                });
            };
        }
    }
    /**
     * End a session.
     * @remarks
     * Send a BYE request, CANCEL request or reject response to end the current Session.
     * Resolves when the request/response is sent, otherwise rejects.
     * Use `onCallTerminated` delegate method to determine if and when Session is terminated.
     */
    terminate() {
        this.logger.log(`[${this.id}] Terminating...`);
        if (!this.session) {
            return Promise.reject(new Error(`Session does not exist.`));
        }
        switch (this.session.state) {
            case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Initial:
                if (this.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"]) {
                    return this.session.cancel().then(() => {
                        this.logger.log(`[${this.id}] Inviter never sent INVITE (canceled)`);
                    });
                }
                else if (this.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Invitation"]) {
                    return this.session.reject().then(() => {
                        this.logger.log(`[${this.id}] Invitation rejected (sent 480)`);
                    });
                }
                else {
                    throw new Error(`Unknown session type.`);
                }
            case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Establishing:
                if (this.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"]) {
                    return this.session.cancel().then(() => {
                        this.logger.log(`[${this.id}] Inviter canceled (sent CANCEL)`);
                    });
                }
                else if (this.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Invitation"]) {
                    return this.session.reject().then(() => {
                        this.logger.log(`[${this.id}] Invitation rejected (sent 480)`);
                    });
                }
                else {
                    throw new Error(`Unknown session type.`);
                }
            case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established:
                return this.session.bye().then(() => {
                    this.logger.log(`[${this.id}] Session ended (sent BYE)`);
                });
            case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Terminating:
                break;
            case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Terminated:
                break;
            default:
                throw new Error(`Unknown state`);
        }
        this.logger.log(`[${this.id}] Terminating in state ${this.session.state}, no action taken`);
        return Promise.resolve();
    }
    initTransfer(lineNumber) {
        return Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__awaiter"])(this, void 0, void 0, function* () {
            this.logger.log(`[${this.id}] Changing Lines...`);
            if (lineNumber === this.curLineNumber) {
                return Promise.resolve();
            }
            if (this.session) {
                if (this.session.state === sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established) {
                    yield this.setLineHold(true, this.curLineNumber);
                }
            }
            this.curLineNumber = lineNumber;
            if (this.session) {
                if (this.session.state === sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established) {
                    yield this.setLineHold(false, this.curLineNumber);
                }
            }
            if (this.delegate && this.delegate.onLineChanged) {
                this.delegate.onLineChanged();
            }
            return Promise.resolve();
        });
    }
    completeTransfer() {
        this.logger.log(`[${this.id}] Completing Transfer...`);
        if (!this.session && this.session.state !== sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established) {
            return Promise.reject(new Error(`Session does not exists.`));
        }
        const oldLine = this.getLine(this.curLineNumber === 0 ? 1 : 0);
        const oldSession = oldLine.session;
        if (!oldSession) {
            return Promise.reject(new Error(`Old Session does not exists.`));
        }
        const curLine = this.getLine(this.curLineNumber);
        if (!curLine.session) {
            return Promise.reject(new Error(`Current session does not exists.`));
        }
        return oldSession.refer(curLine.target);
    }
    initConference(lineNumber, inviterOptions, inviterInviteOptions) {
        return Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__awaiter"])(this, void 0, void 0, function* () {
            this.logger.log(`[${this.id}] Changing Lines for conference...`);
            if (lineNumber === this.curLineNumber) {
                return Promise.resolve();
            }
            this.firstLineNumber = this.curLineNumber;
            this.secondLineNumber = lineNumber;
            this.curLineNumber = 2;
            if (this.delegate && this.delegate.onLineChanged) {
                this.delegate.onLineChanged();
            }
            if (!inviterOptions) {
                inviterOptions = {};
            }
            if (!inviterOptions.sessionDescriptionHandlerOptions) {
                inviterOptions.sessionDescriptionHandlerOptions = {};
            }
            if (!inviterOptions.sessionDescriptionHandlerOptions.constraints) {
                inviterOptions.sessionDescriptionHandlerOptions.constraints = this.constraints;
            }
            const newInviter = new sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"](this.userAgent, this.confTarget, inviterOptions);
            this.sendInvite(newInviter, inviterOptions, inviterInviteOptions).then(() => {
                return;
            });
        });
    }
    completeConference(inviterOptions, inviterInviteOptions) {
        return Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__awaiter"])(this, void 0, void 0, function* () {
            this.logger.log(`[${this.id}] Completing Transfer...`);
            this.curLineNumber = 3;
            const twoLine = this.getLine(this.secondLineNumber);
            const twoSession = twoLine.session;
            if (!twoSession) {
                return Promise.reject(new Error(`Old Session does not exists.`));
            }
            if (!inviterOptions) {
                inviterOptions = {};
            }
            if (!inviterOptions.sessionDescriptionHandlerOptions) {
                inviterOptions.sessionDescriptionHandlerOptions = {};
            }
            if (!inviterOptions.sessionDescriptionHandlerOptions.constraints) {
                inviterOptions.sessionDescriptionHandlerOptions.constraints = this.constraints;
            }
            const newInviter = new sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"](this.userAgent, this.confTarget, inviterOptions);
            this.sendInvite(newInviter, inviterOptions, inviterInviteOptions).then(() => {
                return;
            });
        });
    }
    terminateConference() {
        this.lineSessions.forEach(line => {
            if (line.session) {
                switch (line.session.state) {
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Initial:
                        if (line.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"]) {
                            return line.session.cancel().then(() => {
                                this.logger.log(`[${this.id}] Inviter never sent INVITE (canceled)`);
                            });
                        }
                        else if (line.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Invitation"]) {
                            return line.session.reject().then(() => {
                                this.logger.log(`[${this.id}] Invitation rejected (sent 480)`);
                            });
                        }
                        else {
                            throw new Error(`Unknown session type.`);
                        }
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Establishing:
                        if (line.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Inviter"]) {
                            return line.session.cancel().then(() => {
                                this.logger.log(`[${this.id}] Inviter canceled (sent CANCEL)`);
                            });
                        }
                        else if (line.session instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["Invitation"]) {
                            return line.session.reject().then(() => {
                                this.logger.log(`[${this.id}] Invitation rejected (sent 480)`);
                            });
                        }
                        else {
                            throw new Error(`Unknown session type.`);
                        }
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established:
                        return line.session.bye().then(() => {
                            this.logger.log(`[${this.id}] Session ended (sent BYE)`);
                        });
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Terminating:
                        break;
                    case sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Terminated:
                        break;
                    default:
                        throw new Error(`Unknown state`);
                }
            }
        });
        return Promise.resolve();
    }
    changeLine(lineNumber) {
        return Object(tslib__WEBPACK_IMPORTED_MODULE_0__["__awaiter"])(this, void 0, void 0, function* () {
            this.logger.log(`[${this.id}] Changing Lines...`);
            if (lineNumber === this.curLineNumber) {
                return Promise.resolve();
            }
            if (this.session) {
                if (this.session.state === sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established) {
                    yield this.setLineHold(true, this.curLineNumber);
                }
            }
            this.curLineNumber = lineNumber;
            if (this.session) {
                if (this.session.state === sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established) {
                    yield this.setLineHold(false, this.curLineNumber);
                }
            }
            if (this.delegate && this.delegate.onLineChanged) {
                this.delegate.onLineChanged();
            }
            return Promise.resolve();
        });
    }
    get curLineNumber() {
        return this._curLineNumber;
    }
    set curLineNumber(value) {
        this._curLineNumber = value;
    }
    get firstLineNumber() {
        return this._firstLineNumber;
    }
    set firstLineNumber(value) {
        this._firstLineNumber = value;
    }
    get secondLineNumber() {
        return this._secondLineNumber;
    }
    set secondLineNumber(value) {
        this._secondLineNumber = value;
    }
    get session() {
        if (this.curLineNumber > 1 || this.curLineNumber < 0) {
            return undefined;
        }
        const curLineSession = this.lineSessions[this.curLineNumber];
        return curLineSession.session;
    }
    set session(curSession) {
        if (this.curLineNumber > 1 || this.curLineNumber < 0) {
            return;
        }
        this.lineSessions[this.curLineNumber].session = curSession;
    }
    getLine(lineId) {
        if (lineId > 1 || lineId < 0) {
            return undefined;
        }
        const curLine = this.lineSessions[lineId];
        return curLine;
    }
    setLineMute(mute, lineNumber) {
        const line = this.getLine(lineNumber);
        const lineSession = line.session;
        if (!lineSession) {
            return Promise.reject(new Error(`Session does not exist.`));
        }
        if (lineSession.state !== sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established) {
            return Promise.reject(new Error(`[${this.id}] An established session is required to enable/disable media tracks`));
        }
        line.muted = mute;
        this.enableSenderTracks(!line.held && !line.muted, lineNumber);
    }
    setLineHold(hold, lineNumber) {
        const line = this.getLine(lineNumber);
        const lineSession = line.session;
        if (!lineSession) {
            return Promise.reject(new Error(`Session does not exist.`));
        }
        const session = lineSession;
        // Just resolve if we are already in correct state
        if (line.held === hold) {
            return Promise.resolve();
        }
        const sessionDescriptionHandler = lineSession.sessionDescriptionHandler;
        if (!(sessionDescriptionHandler instanceof sip_js_lib_platform_web_session_description_handler__WEBPACK_IMPORTED_MODULE_2__["SessionDescriptionHandler"])) {
            throw new Error(`Session's session description handler not instance of SessionDescriptionHandler.`);
        }
        const options = {
            requestDelegate: {
                onAccept: () => {
                    line.held = hold;
                    this.enableReceiverTracks(!line.held, lineNumber);
                    this.enableSenderTracks(!line.held && !line.muted, lineNumber);
                    if (this.delegate && this.delegate.onCallHold) {
                        this.delegate.onCallHold(line.held, lineNumber);
                    }
                },
                onReject: () => {
                    this.logger.warn(`[${this.id}] re-invite request was rejected`);
                    this.enableReceiverTracks(!line.held, lineNumber);
                    this.enableSenderTracks(!line.held && !line.muted, lineNumber);
                    if (this.delegate && this.delegate.onCallHold) {
                        this.delegate.onCallHold(line.held, lineNumber);
                    }
                }
            }
        };
        const sessionDescriptionHandlerOptions = session.sessionDescriptionHandlerOptionsReInvite;
        sessionDescriptionHandlerOptions.hold = hold;
        session.sessionDescriptionHandlerOptionsReInvite = sessionDescriptionHandlerOptions;
        // Send re-INVITE
        return lineSession
            .invite(options)
            .then(() => {
            // preemptively enable/disable tracks
            this.setupRemoteMedia();
            this.enableReceiverTracks(!hold, lineNumber);
            this.enableSenderTracks(!hold && !line.muted, lineNumber);
        })
            .catch((error) => {
            if (error instanceof sip_js__WEBPACK_IMPORTED_MODULE_1__["RequestPendingError"]) {
                this.logger.error(`[${this.id}] A hold request is already in progress.`);
            }
            throw error;
        });
    }
    isEstablished() {
        if (!this.session) {
            return false;
        }
        return this.session.state === sip_js__WEBPACK_IMPORTED_MODULE_1__["SessionState"].Established;
    }
    isExistSession() {
        this.lineSessions.forEach((item, index) => {
            if (item.session !== undefined) {
                return false;
            }
        });
        return true;
    }
}


/***/ }),

/***/ "leLN":
/*!**************************************************!*\
  !*** ./src/app/actions/phonecontacts.actions.ts ***!
  \**************************************************/
/*! exports provided: ActionTypes, LoadPhoneContactsBegin, LoadPhoneContactsSuccess, LoadPhoneContactsFailer */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "ActionTypes", function() { return ActionTypes; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneContactsBegin", function() { return LoadPhoneContactsBegin; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneContactsSuccess", function() { return LoadPhoneContactsSuccess; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LoadPhoneContactsFailer", function() { return LoadPhoneContactsFailer; });
var ActionTypes;
(function (ActionTypes) {
    ActionTypes["LoadPhoneContactsBegin"] = "[PhoneContacts] Load data begin";
    ActionTypes["LoadPhoneContactsSuccess"] = "[PhoneContacts] Load data success";
    ActionTypes["LoadPhoneContactsFailer"] = "[PhoneContacts] Load data failure";
})(ActionTypes || (ActionTypes = {}));
class LoadPhoneContactsBegin {
    constructor() {
        this.type = ActionTypes.LoadPhoneContactsBegin;
    }
}
class LoadPhoneContactsSuccess {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneContactsSuccess;
    }
}
class LoadPhoneContactsFailer {
    constructor(payload) {
        this.payload = payload;
        this.type = ActionTypes.LoadPhoneContactsFailer;
    }
}


/***/ }),

/***/ "mH+t":
/*!************************************************!*\
  !*** ./src/app/services/pbxcontrol.service.ts ***!
  \************************************************/
/*! exports provided: DndState, PbxControlService */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "DndState", function() { return DndState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PbxControlService", function() { return PbxControlService; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _angular_common_http__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/common/http */ "tk/3");
/* harmony import */ var _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../actions/phonecontacts.actions */ "leLN");
/* harmony import */ var _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../actions/phoneuser.actions */ "7qFf");
/* harmony import */ var _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ../actions/messagehistories.actions */ "0ZPA");
/* harmony import */ var _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../actions/messagecontacts.actions */ "CyWI");
/* harmony import */ var _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ../actions/phonestate.actions */ "H+lm");
/* harmony import */ var _reducers__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! ../reducers */ "IGZg");
/* harmony import */ var _environments_environment__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! ../../environments/environment */ "AytR");
/* harmony import */ var _ngrx_store__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! @ngrx/store */ "l7P3");












var DndState;
(function (DndState) {
    DndState["Enabled"] = "DND Enabled";
    DndState["Disabled"] = "DND Disabled";
    DndState["NotAllowed"] = "DND Not Allowed";
})(DndState || (DndState = {}));
let baseURL = _environments_environment__WEBPACK_IMPORTED_MODULE_8__["environment"].pbxServiceBaseURL;
class PbxControlService {
    constructor(store, http) {
        this.store = store;
        this.http = http;
        const phoneInfo = JSON.parse(localStorage.getItem(`WebPhone`));
        if (phoneInfo) {
            baseURL = phoneInfo.phoneApi;
        }
    }
    loadPhoneState(extension) {
        this.store.dispatch(new _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_6__["LoadPhoneStateBegin"]({ extension: extension }));
    }
    userGetState(extension) {
        const user_name = localStorage.getItem(`user_name`);
        const soapAction = `"http://tempuri.org/IPBXControl/User_GetState"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><User_GetState xmlns="http://tempuri.org/"><Username>${user_name}</Username><Extension>${extension}</Extension></User_GetState></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    getPhoneState() {
        return this.store.select(_reducers__WEBPACK_IMPORTED_MODULE_7__["getPhoneStateState"]);
    }
    updatePhoneUser(phoneUser) {
        this.store.dispatch(new _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_3__["UpdatePhoneUserBegin"]({ user: phoneUser }));
    }
    loadPhoneUser(email) {
        this.store.dispatch(new _actions_phoneuser_actions__WEBPACK_IMPORTED_MODULE_3__["LoadPhoneUserBegin"]({ email: email }));
    }
    webRtcDemo(email) {
        const soapAction = `"http://tempuri.org/IPBXControl/WebRtcDemo"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><WebRtcDemo xmlns="http://tempuri.org/"><Email>${email}</Email></WebRtcDemo></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    getPhoneUser() {
        return this.store.select(_reducers__WEBPACK_IMPORTED_MODULE_7__["getPhoneUserState"]);
    }
    loadPhoneContacts() {
        this.store.dispatch(new _actions_phonecontacts_actions__WEBPACK_IMPORTED_MODULE_2__["LoadPhoneContactsBegin"]());
    }
    userGetDirecotry() {
        const user_name = localStorage.getItem(`user_name`);
        const soapAction = `"http://tempuri.org/IPBXControl/User_GetDirectory"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><User_GetDirectory xmlns="http://tempuri.org/"><UserKey>${user_name}</UserKey></User_GetDirectory></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    getPhoneContacts() {
        return this.store.select(_reducers__WEBPACK_IMPORTED_MODULE_7__["getPhoneContactsState"]);
    }
    toggleDnd() {
        const user_name = localStorage.getItem(`user_name`);
        const user_id = localStorage.getItem(`user_id`);
        const soapAction = `"http://tempuri.org/IPBXControl/ToggleDnd"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><ToggleDnd xmlns="http://tempuri.org/"><ClientID>${user_id}</ClientID><UserID>${user_name}</UserID></ToggleDnd></s:Body></s:Envelope> `;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        }).toPromise();
    }
    loadMessageContacts() {
        this.store.dispatch(new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_5__["LoadMessageContactsBegin"]());
    }
    messageGetActiveConversations() {
        const user_name = localStorage.getItem(`user_name`);
        const soapAction = `"http://tempuri.org/IPBXControl/Message_GetActiveConversations"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><Message_GetActiveConversations xmlns="http://tempuri.org/"><UserKey>${user_name}</UserKey></Message_GetActiveConversations></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    getMessageContacts() {
        return this.store.select(_reducers__WEBPACK_IMPORTED_MODULE_7__["getMessageContactsState"]);
    }
    addMessageContact(contact) {
        this.store.dispatch(new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_5__["AddMessageContactBegin"]({ contact: contact }));
    }
    messageActivateConversation(addContact) {
        const user_name = localStorage.getItem(`user_name`);
        const soapAction = `"http://tempuri.org/IPBXControl/Message_ActivateConversation"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><Message_ActivateConversation xmlns="http://tempuri.org/"><Username>${user_name}</Username><Extension>${addContact.extension}</Extension></Message_ActivateConversation></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    deleteMessageContact(contact) {
        this.store.dispatch(new _actions_messagecontacts_actions__WEBPACK_IMPORTED_MODULE_5__["DeleteMessageContactBegin"]({ contact: contact }));
    }
    messageHideConversation(hideContact) {
        const user_name = localStorage.getItem(`user_name`);
        const soapAction = `"http://tempuri.org/IPBXControl/Message_HideConversation"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><Message_HideConversation xmlns="http://tempuri.org/"><Username>${user_name}</Username><Extension>${hideContact.extension}</Extension></Message_HideConversation></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    loadMessageHistories(extension) {
        this.store.dispatch(new _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_4__["LoadMessageHistoriesBegin"]({ extension: extension, messageId: 0 }));
    }
    messageGetMessages(payload) {
        const user_name = localStorage.getItem(`user_name`);
        const soapAction = `"http://tempuri.org/IPBXControl/Message_GetMessages"`;
        const body = `<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><Message_GetMessages xmlns="http://tempuri.org/"><Username>${user_name}</Username><Extension>${payload.extension}</Extension><messageid>${payload.messageId}</messageid></Message_GetMessages></s:Body></s:Envelope>`;
        return this.http.post(baseURL, body, {
            headers: new _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpHeaders"]()
                .set('Content-Type', 'text/xml; charset=utf-8')
                .append('Accept', '*/*')
                .append('Access-Control-Allow-Methods', 'GET,POST')
                .append('Access-Control-Allow-Origin', '*')
                .append('Content-Encoding', 'gzip, deflate, br')
                .append('SOAPAction', soapAction),
            responseType: 'text'
        });
    }
    getMessageHistories() {
        return this.store.select(_reducers__WEBPACK_IMPORTED_MODULE_7__["getMessageHistoriesState"]);
    }
    updateMessageHistories(histories) {
        this.store.dispatch(new _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_4__["UpdateMessageHistories"]({ histories: histories }));
    }
    addMessageHistory(history) {
        this.store.dispatch(new _actions_messagehistories_actions__WEBPACK_IMPORTED_MODULE_4__["AddMessageHistory"]({ history: history }));
    }
}
PbxControlService.ɵfac = function PbxControlService_Factory(t) { return new (t || PbxControlService)(_angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵinject"](_ngrx_store__WEBPACK_IMPORTED_MODULE_9__["Store"]), _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵinject"](_angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpClient"])); };
PbxControlService.ɵprov = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjectable"]({ token: PbxControlService, factory: PbxControlService.ɵfac, providedIn: 'root' });
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](PbxControlService, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["Injectable"],
        args: [{
                providedIn: 'root'
            }]
    }], function () { return [{ type: _ngrx_store__WEBPACK_IMPORTED_MODULE_9__["Store"] }, { type: _angular_common_http__WEBPACK_IMPORTED_MODULE_1__["HttpClient"] }]; }, null); })();


/***/ }),

/***/ "mQzw":
/*!******************************************!*\
  !*** ./src/app/utilities/sound-meter.ts ***!
  \******************************************/
/*! exports provided: LocalSoundMeter, RemoteSoundMeter */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "LocalSoundMeter", function() { return LocalSoundMeter; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "RemoteSoundMeter", function() { return RemoteSoundMeter; });
class LocalSoundMeter {
    constructor(context) {
        this.inputInstant = 0.0;
        this._audioContext = context;
        this.script = context.createScriptProcessor(2048, 1, 1);
        this.script.onaudioprocess = (event) => {
            const input = event.inputBuffer.getChannelData(0);
            let inputSum = 0.0;
            for (let i = 0; i < input.length; ++i) {
                inputSum += input[i] * input[i];
            }
            this.inputInstant = Math.sqrt(inputSum / input.length) * 500;
            this.inputInstant = this.inputInstant > 100 ? 100 : this.inputInstant;
        };
    }
    connectToSource(stream, callback) {
        try {
            this._audioSource = this._audioContext.createMediaStreamSource(stream);
            this._audioSource.connect(this.script);
            this.script.connect(this._audioContext.destination);
            if (callback !== undefined) {
                callback(null);
            }
        }
        catch (e) {
            console.error(e);
            if (callback !== undefined) {
                callback(e);
            }
        }
    }
    stop() {
        this._audioSource.disconnect();
        this.script.disconnect();
    }
}
class RemoteSoundMeter {
    constructor(context) {
        this._audioLevels = [0];
        this._audioAnalyser = [];
        this._freqs = [];
        this._audioContext = context;
    }
    connectToSource(stream, callback) {
        try {
            this._audioSource = this._audioContext.createMediaStreamSource(stream);
            this._audioGain = this._audioContext.createGain();
            this._audioChannelSplitter = this._audioContext.createChannelSplitter(this._audioSource.channelCount);
            this._audioSource.connect(this._audioGain);
            this._audioGain.connect(this._audioChannelSplitter);
            for (let i = 0; i < this._audioSource.channelCount; i++) {
                this._audioAnalyser[i] = this._audioContext.createAnalyser();
                this._audioAnalyser[i].minDecibels = -100;
                this._audioAnalyser[i].maxDecibels = 0;
                this._audioAnalyser[i].smoothingTimeConstant = 0.8;
                this._audioAnalyser[i].fftSize = 32;
                this._freqs[i] = new Uint8Array(this._audioAnalyser[i].frequencyBinCount);
                this._audioChannelSplitter.connect(this._audioAnalyser[i], i, 0);
            }
            if (callback !== undefined) {
                callback(null);
            }
        }
        catch (e) {
            console.error(e);
            if (callback !== undefined) {
                callback(e);
            }
        }
    }
    calculateAudioLevels() {
        let outputSum = 0.0;
        for (let channelI = 0; channelI < this._audioAnalyser.length; channelI++) {
            this._audioAnalyser[channelI].getByteFrequencyData(this._freqs[channelI]);
            let value = 0;
            for (let freqBinI = 0; freqBinI < this._audioAnalyser[channelI].frequencyBinCount; freqBinI++) {
                value = Math.max(value, this._freqs[channelI][freqBinI]);
            }
            this._audioLevels[channelI] = value / 256;
            outputSum += this._audioLevels[channelI] * this._audioLevels[channelI];
        }
        let outputInstant = Math.sqrt(outputSum / this._audioAnalyser.length) * 100;
        outputInstant = outputInstant > 100 ? 100 : outputInstant;
        return outputInstant;
    }
    stop() {
        this._audioGain.disconnect();
        this._audioSource.disconnect();
    }
}


/***/ }),

/***/ "moEH":
/*!***********************************************************************!*\
  !*** ./src/app/utilities/platform/web/transport/transport-options.ts ***!
  \***********************************************************************/
/*! no exports provided */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);



/***/ }),

/***/ "nR2K":
/*!************************************************!*\
  !*** ./src/app/reducers/phonestate.reducer.ts ***!
  \************************************************/
/*! exports provided: initialState, reducer, getPhoneState */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "initialState", function() { return initialState; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "reducer", function() { return reducer; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getPhoneState", function() { return getPhoneState; });
/* harmony import */ var _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./../actions/phonestate.actions */ "H+lm");

const initialState = {
    phoneState: null,
    loading: false,
    error: null
};
function reducer(state = initialState, action) {
    switch (action.type) {
        case _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneStateBegin: {
            return Object.assign(Object.assign({}, state), { loading: true, error: null });
        }
        case _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneStateSuccess: {
            return Object.assign(Object.assign({}, state), { loading: false, phoneState: action.payload.phoneState });
        }
        case _actions_phonestate_actions__WEBPACK_IMPORTED_MODULE_0__["ActionTypes"].LoadPhoneStateFailer: {
            return Object.assign(Object.assign({}, state), { loading: false, error: action.payload.error });
        }
        default: {
            return state;
        }
    }
}
const getPhoneState = (state) => state.phoneState;


/***/ }),

/***/ "sJeX":
/*!**************************************!*\
  !*** ./src/app/models/phonestate.ts ***!
  \**************************************/
/*! exports provided: PhoneState */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "PhoneState", function() { return PhoneState; });
class PhoneState {
}


/***/ }),

/***/ "vQMo":
/*!***************************************!*\
  !*** ./src/app/utilities/ui-utils.ts ***!
  \***************************************/
/*! exports provided: getDiv, getSpan, getButtons, setInputValue, addInputValue, delInputValue, getInputValue, setButtonText, getButtonText, getAudio, getVideo, getButton */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getDiv", function() { return getDiv; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getSpan", function() { return getSpan; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getButtons", function() { return getButtons; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "setInputValue", function() { return setInputValue; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "addInputValue", function() { return addInputValue; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "delInputValue", function() { return delInputValue; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getInputValue", function() { return getInputValue; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "setButtonText", function() { return setButtonText; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getButtonText", function() { return getButtonText; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getAudio", function() { return getAudio; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getVideo", function() { return getVideo; });
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "getButton", function() { return getButton; });
function getDiv(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLDivElement)) {
        throw new Error(`Element "${id}" not a div element.`);
    }
    return el;
}
function getSpan(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLSpanElement)) {
        throw new Error(`Element "${id}" not a span element.`);
    }
    return el;
}
function getButtons(id) {
    const els = document.getElementsByClassName(id);
    if (!els.length) {
        throw new Error(`Elements "${id}" not found.`);
    }
    const buttons = [];
    for (let i = 0; i < els.length; i++) {
        const el = els[i];
        if (!(el instanceof HTMLButtonElement)) {
            throw new Error(`Element ${i} of "${id}" not a button element.`);
        }
        buttons.push(el);
    }
    return buttons;
}
function setInputValue(id, val) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLInputElement)) {
        throw new Error(`Element "${id}" not a input element.`);
    }
    el.value = val;
}
function addInputValue(id, val) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLInputElement)) {
        throw new Error(`Element "${id}" not a input element.`);
    }
    const curVal = el.value;
    el.value = curVal + val;
}
function delInputValue(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLInputElement)) {
        throw new Error(`Element "${id}" not a input element.`);
    }
    const curVal = el.value;
    el.value = curVal.substr(0, curVal.length - 1);
}
function getInputValue(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLInputElement)) {
        throw new Error(`Element "${id}" not a input element`);
    }
    return el.value;
}
function setButtonText(id, val) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLButtonElement)) {
        throw new Error(`Element "${id}" not a button element.`);
    }
    el.innerHTML = val;
}
function getButtonText(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLButtonElement)) {
        throw new Error(`Element "${id}" not a button element.`);
    }
    return el.innerHTML;
}
function getAudio(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLAudioElement)) {
        throw new Error(`Element "${id}" not found or not an audio element.`);
    }
    return el;
}
function getVideo(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLVideoElement)) {
        throw new Error(`Element "${id}" not found or not a video element.`);
    }
    return el;
}
function getButton(id) {
    const el = document.getElementById(id);
    if (!(el instanceof HTMLButtonElement)) {
        throw new Error(`Element "${id}" not found or not a button element`);
    }
    return el;
}


/***/ }),

/***/ "vY5A":
/*!***************************************!*\
  !*** ./src/app/app-routing.module.ts ***!
  \***************************************/
/*! exports provided: AppRoutingModule */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "AppRoutingModule", function() { return AppRoutingModule; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _angular_router__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/router */ "tyNb");




const routes = [];
class AppRoutingModule {
}
AppRoutingModule.ɵmod = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineNgModule"]({ type: AppRoutingModule });
AppRoutingModule.ɵinj = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjector"]({ factory: function AppRoutingModule_Factory(t) { return new (t || AppRoutingModule)(); }, imports: [[_angular_router__WEBPACK_IMPORTED_MODULE_1__["RouterModule"].forRoot(routes)], _angular_router__WEBPACK_IMPORTED_MODULE_1__["RouterModule"]] });
(function () { (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵsetNgModuleScope"](AppRoutingModule, { imports: [_angular_router__WEBPACK_IMPORTED_MODULE_1__["RouterModule"]], exports: [_angular_router__WEBPACK_IMPORTED_MODULE_1__["RouterModule"]] }); })();
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](AppRoutingModule, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["NgModule"],
        args: [{
                imports: [_angular_router__WEBPACK_IMPORTED_MODULE_1__["RouterModule"].forRoot(routes)],
                exports: [_angular_router__WEBPACK_IMPORTED_MODULE_1__["RouterModule"]]
            }]
    }], null, null); })();


/***/ }),

/***/ "vnLA":
/*!*********************************************************************!*\
  !*** ./src/app/utilities/platform/web/end-user/end-user-options.ts ***!
  \*********************************************************************/
/*! no exports provided */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);



/***/ }),

/***/ "vvyD":
/*!************************************!*\
  !*** ./src/app/material.module.ts ***!
  \************************************/
/*! exports provided: MaterialModule */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony export (binding) */ __webpack_require__.d(__webpack_exports__, "MaterialModule", function() { return MaterialModule; });
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _angular_material_radio__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! @angular/material/radio */ "QibW");
/* harmony import */ var _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! @angular/material/slider */ "5RNC");
/* harmony import */ var _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/material/progress-bar */ "bv9b");
/* harmony import */ var _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! @angular/material/icon */ "NFeN");
/* harmony import */ var _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! @angular/material/form-field */ "kmnG");
/* harmony import */ var _angular_material_input__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! @angular/material/input */ "qFsG");
/* harmony import */ var _angular_material_button__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! @angular/material/button */ "bTqV");
/* harmony import */ var _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__ = __webpack_require__(/*! @angular/material/divider */ "f0Cb");
/* harmony import */ var _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__ = __webpack_require__(/*! @angular/material/menu */ "STbY");











class MaterialModule {
}
MaterialModule.ɵmod = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineNgModule"]({ type: MaterialModule });
MaterialModule.ɵinj = _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵdefineInjector"]({ factory: function MaterialModule_Factory(t) { return new (t || MaterialModule)(); }, imports: [[
            _angular_material_radio__WEBPACK_IMPORTED_MODULE_1__["MatRadioModule"],
            _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__["MatSliderModule"],
            _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__["MatProgressBarModule"],
            _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIconModule"],
            _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__["MatFormFieldModule"],
            _angular_material_input__WEBPACK_IMPORTED_MODULE_6__["MatInputModule"],
            _angular_material_button__WEBPACK_IMPORTED_MODULE_7__["MatButtonModule"],
            _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__["MatDividerModule"],
            _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuModule"]
        ], _angular_material_radio__WEBPACK_IMPORTED_MODULE_1__["MatRadioModule"],
        _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__["MatSliderModule"],
        _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__["MatProgressBarModule"],
        _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIconModule"],
        _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__["MatFormFieldModule"],
        _angular_material_input__WEBPACK_IMPORTED_MODULE_6__["MatInputModule"],
        _angular_material_button__WEBPACK_IMPORTED_MODULE_7__["MatButtonModule"],
        _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__["MatDividerModule"],
        _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuModule"]] });
(function () { (typeof ngJitMode === "undefined" || ngJitMode) && _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵɵsetNgModuleScope"](MaterialModule, { imports: [_angular_material_radio__WEBPACK_IMPORTED_MODULE_1__["MatRadioModule"],
        _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__["MatSliderModule"],
        _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__["MatProgressBarModule"],
        _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIconModule"],
        _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__["MatFormFieldModule"],
        _angular_material_input__WEBPACK_IMPORTED_MODULE_6__["MatInputModule"],
        _angular_material_button__WEBPACK_IMPORTED_MODULE_7__["MatButtonModule"],
        _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__["MatDividerModule"],
        _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuModule"]], exports: [_angular_material_radio__WEBPACK_IMPORTED_MODULE_1__["MatRadioModule"],
        _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__["MatSliderModule"],
        _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__["MatProgressBarModule"],
        _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIconModule"],
        _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__["MatFormFieldModule"],
        _angular_material_input__WEBPACK_IMPORTED_MODULE_6__["MatInputModule"],
        _angular_material_button__WEBPACK_IMPORTED_MODULE_7__["MatButtonModule"],
        _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__["MatDividerModule"],
        _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuModule"]] }); })();
/*@__PURE__*/ (function () { _angular_core__WEBPACK_IMPORTED_MODULE_0__["ɵsetClassMetadata"](MaterialModule, [{
        type: _angular_core__WEBPACK_IMPORTED_MODULE_0__["NgModule"],
        args: [{
                imports: [
                    _angular_material_radio__WEBPACK_IMPORTED_MODULE_1__["MatRadioModule"],
                    _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__["MatSliderModule"],
                    _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__["MatProgressBarModule"],
                    _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIconModule"],
                    _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__["MatFormFieldModule"],
                    _angular_material_input__WEBPACK_IMPORTED_MODULE_6__["MatInputModule"],
                    _angular_material_button__WEBPACK_IMPORTED_MODULE_7__["MatButtonModule"],
                    _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__["MatDividerModule"],
                    _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuModule"]
                ],
                exports: [
                    _angular_material_radio__WEBPACK_IMPORTED_MODULE_1__["MatRadioModule"],
                    _angular_material_slider__WEBPACK_IMPORTED_MODULE_2__["MatSliderModule"],
                    _angular_material_progress_bar__WEBPACK_IMPORTED_MODULE_3__["MatProgressBarModule"],
                    _angular_material_icon__WEBPACK_IMPORTED_MODULE_4__["MatIconModule"],
                    _angular_material_form_field__WEBPACK_IMPORTED_MODULE_5__["MatFormFieldModule"],
                    _angular_material_input__WEBPACK_IMPORTED_MODULE_6__["MatInputModule"],
                    _angular_material_button__WEBPACK_IMPORTED_MODULE_7__["MatButtonModule"],
                    _angular_material_divider__WEBPACK_IMPORTED_MODULE_8__["MatDividerModule"],
                    _angular_material_menu__WEBPACK_IMPORTED_MODULE_9__["MatMenuModule"]
                ]
            }]
    }], null, null); })();


/***/ }),

/***/ "weIy":
/*!***********************************************************!*\
  !*** ./src/app/utilities/platform/web/transport/index.ts ***!
  \***********************************************************/
/*! exports provided: Transport */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _transport__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./transport */ "V6EA");
/* harmony reexport (safe) */ __webpack_require__.d(__webpack_exports__, "Transport", function() { return _transport__WEBPACK_IMPORTED_MODULE_0__["Transport"]; });

/* harmony import */ var _transport_options__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./transport-options */ "moEH");
/* empty/unused harmony star reexport *//**
 * A Transport implementation for web browsers.
 * @packageDocumentation
 */




/***/ }),

/***/ "zUnb":
/*!*********************!*\
  !*** ./src/main.ts ***!
  \*********************/
/*! no exports provided */
/***/ (function(module, __webpack_exports__, __webpack_require__) {

"use strict";
__webpack_require__.r(__webpack_exports__);
/* harmony import */ var _angular_core__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! @angular/core */ "fXoL");
/* harmony import */ var _environments_environment__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./environments/environment */ "AytR");
/* harmony import */ var _app_app_module__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./app/app.module */ "ZAI4");
/* harmony import */ var _angular_platform_browser__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! @angular/platform-browser */ "jhN1");




if (_environments_environment__WEBPACK_IMPORTED_MODULE_1__["environment"].production) {
    Object(_angular_core__WEBPACK_IMPORTED_MODULE_0__["enableProdMode"])();
}
_angular_platform_browser__WEBPACK_IMPORTED_MODULE_3__["platformBrowser"]().bootstrapModule(_app_app_module__WEBPACK_IMPORTED_MODULE_2__["AppModule"])
    .catch(err => console.error(err));


/***/ }),

/***/ "zn8P":
/*!******************************************************!*\
  !*** ./$$_lazy_route_resource lazy namespace object ***!
  \******************************************************/
/*! no static exports found */
/***/ (function(module, exports) {

function webpackEmptyAsyncContext(req) {
	// Here Promise.resolve().then() is used instead of new Promise() to prevent
	// uncaught exception popping up in devtools
	return Promise.resolve().then(function() {
		var e = new Error("Cannot find module '" + req + "'");
		e.code = 'MODULE_NOT_FOUND';
		throw e;
	});
}
webpackEmptyAsyncContext.keys = function() { return []; };
webpackEmptyAsyncContext.resolve = webpackEmptyAsyncContext;
module.exports = webpackEmptyAsyncContext;
webpackEmptyAsyncContext.id = "zn8P";

/***/ })

},[[0,"runtime","vendor"]]]);
//# sourceMappingURL=main.js.map