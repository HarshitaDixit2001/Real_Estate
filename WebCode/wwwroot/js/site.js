 
$(window).on('load', function () { $("#global-loader").fadeOut(); });
 

var showLoader = function (form) {
    if ($(form).length && !$(form).valid()) { return false; }
    $("#global-loader").fadeIn();
    return true;
};
 
var hideLoader = function () { $("#global-loader").fadeOut(); };
$(function () {
    $("#global-loader").hide();
    setTimeout(function () { $("#global-loader").fadeOut(); }, 5000);
});

const formatINR = v => isFinite(v = Number(v)) ? v.toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '';
const parseDate = d => d ? d.split("-").reverse().join("/") : null;
