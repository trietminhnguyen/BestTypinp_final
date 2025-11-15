
document.addEventListener("DOMContentLoaded", function () {
    var inputField = document.getElementById("inputfield");
    if (inputField) {
        inputField.focus();
    }
});

$(document).ready(function () {
    $('#table-rank').DataTable();
    $('#table-tests').DataTable();
    $('#table-global').DataTable();
});

$(document).ready(function () {
    // Lấy tất cả các nút bằng class 'button__rank-background'
    const buttons = $(".button__rank-background");

    // Lấy tất cả các tab__pane-wrapper
    const panes = $(".tab__pane-wrapper");

    // Xử lý sự kiện click cho mỗi nút
    buttons.click(function () {
        // Loại bỏ lớp 'show' từ tất cả các nút
        buttons.removeClass("show");

        // Thêm lớp 'show' cho nút được click
        $(this).addClass("show");

        // Ẩn tất cả các tab__pane-wrapper
        panes.hide();

        // Lấy ID của tab tương ứng với nút được click
        const tabId = $(this).data("tab");

        // Hiển thị tab__pane-wrapper có ID tương ứng
        $("#" + tabId).show();
    });
});


$(document).ready(function () {
    var isModalOpen = false;
    //Xử lý trải nghiệm người dùng
    $(document).on('keydown', function (e) {
        switch (e.which) {
            case 27:
                if ($("#fillter").hasClass("full-screen")) {
                    $("#fillter").removeClass("full-screen")
                    $("#container__fillter").removeClass("fillter-div");
                } else {
                    $("#yes").addClass("active");
                    $("#no").removeClass("active");
                    $("#overlay").show();
                    $("#modal-question").show();
                    $("body").css("overflow", "hidden");
                    isModalOpen = true;
                }
                break;
            case 39:
                if (isModalOpen) {
                    $("#yes").addClass("active");
                    $("#no").removeClass("active");
                }
                break;
            case 37:
                if (isModalOpen) {
                    $("#no").addClass("active");
                    $("#yes").removeClass("active");
                }
                break;
            case 13:
                if (isModalOpen) {
                    if ($("#yes").hasClass("active")) {
                        resetGame();
                    }
                    $("#overlay, #modal-question").hide();
                    $("body").css("overflow", "");
                    isModalOpen = false;
                }
                break;
            case 116:
                e.preventDefault();
                if (isModalOpen) {
                    $("#overlay").hide();
                    $("#modal-question").hide();
                    $("body").css("overflow", "");
                    resetGame();
                } else {
                    resetGame();
                }
                break;
        }
    });
    $("#yes").click(function () {
        resetGame();
        $("#overlay").hide();
        $("#modal-question").hide();
        $("body").css("overflow", "");
        isModalOpen = false;
    })
    $("#no").click(function () {
        $("#overlay").hide();
        $("#modal-question").hide();
        $("body").css("overflow", "");
        isModalOpen = false;
    })

    function ToastSuccess(title, content, shouldReload) {
        // Success Toast
        Swal.fire({
            icon: 'success',
            title: title,
            html: `<strong>${content}</strong>`,
            showCloseButton: true,
            showConfirmButton: true,
            confirmButtonText: 'OK',
            didClose: function () {
                // Sự kiện này sẽ được gọi khi Toast đóng
                if (shouldReload) {
                    location.reload();
                }
            }
        });
    }
    function ToastError(content) {
        // Error Toast
        Swal.fire({
            icon: 'error',
            title: "Thông báo",
            html: `<strong>${content}</strong>`,
            showCloseButton: true,
            showConfirmButton: true,
            confirmButtonText: 'OK',
        });
    }

    //Xử lý hiển thị UserProgess
    $(document).ready(function () {
        $.ajax({
            type: 'post',
            url: '/TypingTestAdvanced/HandleShowUserProgess',
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.code == 200) {
                    $("#wpmbest").text(response.data.WPMTotNhat + " từ/phút");
                    $("#sumword").text(response.data.SoTuDaGo);
                    $("#sumtest").text(response.data.SoBaiKiemTra);
                    $("#sumcompetition").text(response.data.CuocThiThamGia);
                } else if (response.code == 400) {
                    $("#wpmbest").text("0 từ/phút");
                    $("#sumword").text("0");
                    $("#sumtest").text("0");
                    $("#sumcompetition").text("0");
                } else {
                    //console.log(response.msg);
                }
            },
            error: function (err) {
                console.log("Error:", err);
            }
        });
    });



    //Xử lý typing test
    var isSpeak = false;
    var totalWrongCharacters = 0;
    var totalCorrectCharacters = 0;
    var isFullScreen = false;
    var totalCharacters = 0;
    var totalCorrectWords = 0;
    var totalWrongWords = 0;
    var accuracyPercentage = 0;
    var totalWord = 0;
    var checkShowNext = 0;
    var currentWord = 1;
    var startTime = 60;
    var timerInterval;
    var typingStarted = false;
    var flagLanguage = "Vietnamese";
    var wpm = 0;
    var wordArray = [];
    var exerCiseTextId = 0;

    $(".nav__select-language").on("change", function () {
        // Lấy giá trị ngôn ngữ đã chọn
        flagLanguage = $(this).val();

        // Gọi hàm resetGame() với giá trị ngôn ngữ đã chọn
        resetGame();
    });

    $("#checkbox").change(function () {
        if ($(this).is(":checked")) {
            isFullScreen = true;
        } else {
            isFullScreen = false;
        }
    });
    $("#checkboxspeak").change(function () {
        if ($(this).is(":checked")) {
            isSpeak = true;
        } else {
            isSpeak = false;
        }
    });

    //Xử lý lấy danh sách từ
    function getExerciseText() {
        $(document).ready(function () {
            $.ajax({
                type: 'post',
                url: '/TypingTestAdvanced/GetExerciseText',
                data: {
                    exerciseid: 2,
                    language: flagLanguage
                },
                success: function (response) {
                    if (response.code == 200) {
                        wordArray = response.data;
                        exerCiseTextId = response.exercisetextid; 
                        renderWords(wordArray);
                        //console.log(wordArray)
                        //console.log(exerCiseTextId)
                    } else {
                        console.log(response.msg);
                    }
                },
                error: function (err) {
                    console.log("Error:", err);
                }
            });
        });
    }

    function countVisibleChildren(container, children) {
        var visibleCount = 0;
        var containerRect = container[0].getBoundingClientRect();

        children.each(function () {
            var childRect = this.getBoundingClientRect();

            if (
                childRect.top >= containerRect.top &&
                childRect.bottom <= containerRect.bottom
            ) {
                visibleCount++;
            }
        });

        return visibleCount;
    }

    function toggleFullScreen(enableFullScreen) {
        if (enableFullScreen) {
            $("#fillter").addClass("full-screen");
            $("#container__fillter").addClass("fillter-div");
        } else {
            $("#fillter").removeClass("full-screen");
            $("#container__fillter").removeClass("fillter-div");
        }
    }

    function updateInfoPlayer() {
        var spans = document.querySelectorAll('.word');

        for (let i = 0; i < spans.length; i++) {
            // Đếm số từ và ký tự đúng
            if (spans[i].classList.contains('correct')) {
                totalCorrectWords++;
                totalCorrectCharacters += spans[i].innerText.length;
            }
            // Đếm số từ và ký tự sai
            if (spans[i].classList.contains('wrong')) {
                totalWrongWords++;
                totalWrongCharacters += spans[i].innerText.length;
            }
        }

        // Cập nhật tổng số ký tự đã gõ
        totalCharacters = totalCorrectCharacters + totalWrongCharacters;
        if (totalCorrectWords - 10 > totalWrongWords) {
            wpm = Math.round((totalCharacters / 5 / (60 - startTime)) * 60);
            wpm = wpm < 0 || !wpm || wpm === Infinity ? 0 : wpm;
            $("#keystroke").html(`( <span style="color: green;">${totalCorrectCharacters}</span> | <span style="color: red;">${totalWrongCharacters}</span> )   ${totalCharacters}`);
        } else {
            wpm = Math.round(totalCorrectCharacters / 5);
            $("#keystroke").html(`( <span style="color: green;">${totalCorrectCharacters}</span> | <span style="color: red;">${totalWrongWords}</span> )   ${totalCorrectCharacters + totalWrongWords}`);
        }
        $("#wpm").text(wpm + " WPM");

        totalWord = totalCorrectWords + totalWrongWords;
        accuracyPercentage = totalWord === 0 ? 0 : (totalCorrectWords / totalWord) * 100;
        $("#accuracy").text(accuracyPercentage.toFixed(2) + "%");

        $("#correctword").html(`<span style="color: green;">${totalCorrectWords}</span>`);

        $("#wrongword").html(`<span style="color: red;">${totalWrongWords}</span>`);
    }

    function startTimer() {
        timerInterval = setInterval(function () {
            startTime--;
            updateTimer();
            if (startTime <= 0) {
                clearInterval(timerInterval);
                disableInput();
                updateInfoPlayer();
                toggleFullScreen(false);
                setTimeout(function () {
                    $("#quote").addClass("slide-up").hide()
                    $("#result-test").show();
                    $("#result-test").addClass("slide-down");
                }, 500)
                $("#inputfield").val('');
                var currentTimestamp = new Date().getTime();
                $.ajax({
                    type: 'post',
                    url: '/TypingTestAdvanced/HandleSaveResult',
                    data: {
                        sumword: totalWord,
                        accuracy: parseFloat(accuracyPercentage.toFixed(2)),
                        exercise: exerCiseTextId,
                        wpm: wpm,
                        mistakes: totalWrongWords,
                        correctwords: totalCorrectWords,
                        timestamp: currentTimestamp,
                        totalcharacters: totalCharacters
                    },
                    success: function (response) {
                        if (response.code == 200) {
                            console.log(response.msg);
                        } else if (response.code == 400) {
                            ToastError(response.msg);
                        } else {
                            //console.log(response.msg);
                        }
                    },
                    error: function (err) {
                        console.log("Error:", err);
                    }
                });
            }
        }, 1000);
    }

    function updateTimer() {
        var minutes = Math.floor(startTime / 60);
        var seconds = startTime % 60;
        var formattedTime = minutes + ":" + (seconds < 10 ? "0" + seconds : seconds);
        $("#timer").text(formattedTime);
    }
   
    function disableInput() {
        $("#inputfield").prop("disabled", true);
        $(".highlight").removeClass("highlight");
        $(".checkhighlight").removeClass("checkhighlight");
    }


    function resetGame() {
        $("#fillter").hide();
        $(".psoload").show();
        setTimeout(function () {
            $("#fillter").show();
            $("#quote").show();
            $("#container__fillter").show();
            $("#container__fillter").addClass("slide-down");
            $(".psoload").hide();
            $("#inputfield").focus();
        }, 500);
        clearInterval(timerInterval);
        $("#inputfield").val("");
        $("#inputfield").prop("disabled", false);

        $(".correct").removeClass("correct");
        $(".wrong").removeClass("wrong");
        $(".disabled").removeClass("disabled");
        wpm = 0;
        currentWord = 1;
        totalCharacters = 0;
        totalCorrectCharacters = 0;
        totalWrongCharacters = 0;
        totalCorrectWords = 0;
        totalWrongWords = 0;
        accuracyPercentage = 0;
        totalWord = 0;
        startTime = 60;
        typingStarted = false;
        updateTimer();
        getExerciseText();      
    }

    function highlightNextWord() {
        $(".highlight").removeClass("highlight");
        $("#word" + currentWord).addClass("highlight");
        if (isSpeak) {
            var text = $("#word" + currentWord).text()
            var speech = new SpeechSynthesisUtterance(text);
            speech.lang = "vi-VN"; // Chọn ngôn ngữ tiếng Việt
            window.speechSynthesis.speak(speech);
        }
    }
    var arrchar = [];
    $("#inputfield").on("input", function (event) {

        if (!typingStarted) {
            typingStarted = true;
            setTimeout(function () {
                var container = $("#quote");
                var childElements = container.find(".word");
                checkShowNext = countVisibleChildren(container, childElements);
            }, 5000)

            startTimer();
        }
        if (isFullScreen) {
            toggleFullScreen(true);
        }
        var currentValue = $(this).val();
        // Xác định ký tự mới bằng cách so sánh độ dài của mảng arrchar với giá trị hiện tại
        if (arrchar.join("").length < currentValue.length) {
            arrchar.push(currentValue.slice(-1)); // Chỉ thêm ký tự mới nhất
        } else {
            // Xử lý xóa: Cập nhật lại mảng arrchar dựa trên giá trị hiện tại của input
            arrchar = currentValue.split("");
        }

        var charEntered = $(this).val().slice(-1);

        if (/\s/g.test(charEntered)) {
            if ($("#inputfield").val().length == 1) {
                $("#inputfield").val("");
            } else {
                checkWord();
                if (currentWord == checkShowNext) {
                    for (i = 1; i < checkShowNext; i++) {
                        $("#word" + i).hide();
                    }
                    var container = $("#quote");
                    var childElements = container.find(".word");
                    checkShowNext = countVisibleChildren(container, childElements) + currentWord - 1;
                }
            }
        } else {
            checkCurrentWord();
        }
    });
    // Hàm normalize chuỗi tiếng Việt để so sánh chính xác
    function normalizeString(str) {
        if (!str) return str;
        // Normalize về dạng NFC (Normalized Form Composed) để xử lý đúng tiếng Việt có dấu
        return str.normalize('NFC');
    }

    function checkCurrentWord() {
        var inputText = normalizeString($("#inputfield").val());
        var targetWord = normalizeString($("#word" + currentWord).text());

        if (inputText == targetWord.substring(0, inputText.length)) {
            $("#word" + currentWord).removeClass("correct checkhighlight").addClass("highlight");
        } else {
            $("#word" + currentWord).removeClass("correct highlight").addClass("checkhighlight");
        }
    }

    function checkWord() {

        var inputText = normalizeString($("#inputfield").val().trim());
        var targetWord = normalizeString($("#word" + currentWord).text());

        var textErrors = JSON.parse(localStorage.getItem("textErrors")) || [];

        if (inputText === targetWord && arrchar.length - 1 == targetWord.length) {
            $("#word" + currentWord).addClass("correct");
        } else {
            $("#word" + currentWord).removeClass("checkhighlight").addClass("wrong");

            // ✅ Chỉ lưu từ sai vào localStorage
            let existing = textErrors.find(e => e.text === targetWord);
            if (existing) {
                existing.count += 1;
            } else {
                textErrors.push({ text: targetWord, count: 1 });
            }
            localStorage.setItem("textErrors", JSON.stringify(textErrors));
        }
        arrchar = [];
        currentWord++;

        if (currentWord <= 200) {
            highlightNextWord();
        } else {
            disableInput();
        }
        $("#inputfield").val("");
    }

    function renderWords(wordsArray) {
        var container = $("#quote");
        container.empty();

        for (var i = 0; i < wordsArray.length; i++) {
            container.append("<span class='word' id='word" + (i + 1) + "'>" + wordsArray[i] + "</span>\n");
        }
        highlightNextWord();
    }

    $(".btn-reset").on("click", function () {
        resetGame();
    });

    resetGame();
});




