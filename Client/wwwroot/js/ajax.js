window.loadAjax = function () {
    console.log("Register ajax event");

    $(document).on('click', '.ajax-postable', async function (e) {

        e.preventDefault();

        const $trigger = $(this);

        if ($trigger.data('loading')) {
            return;
        }

        const confirmText = $trigger.data('confirm');
        const extraText = $trigger.data('extra');

        if (confirmText) {
            const isDanger = /khóa|vô hiệu hóa|xóa|đóng|deactivate|delete|block/i.test(confirmText);
            const isSuccess = /kích hoạt|mở|activate|enable/i.test(confirmText);

            const iconType = $trigger.data('confirm-icon') || (isDanger ? 'warning' : (isSuccess ? 'question' : 'question'));
            const confirmBtnText = $trigger.data('confirm-btn') || 'Đồng ý';
            const cancelBtnText = $trigger.data('cancel-btn') || 'Hủy bỏ';
            const confirmBtnClass = $trigger.data('confirm-class') || (isDanger ? 'btn btn-danger px-4 rounded-pill' : (isSuccess ? 'btn btn-success px-4 rounded-pill' : 'btn btn-primary px-4 rounded-pill'));

            let check = await Swal.fire({
                title: confirmText,
                text: extraText,
                icon: iconType,
                showCancelButton: true,
                confirmButtonText: confirmBtnText,
                cancelButtonText: cancelBtnText,
                customClass: {
                    actions: 'd-flex gap-3 justify-content-center mt-3',
                    confirmButton: confirmBtnClass + ' me-3 shadow-none',
                    cancelButton: 'btn btn-light px-4 rounded-pill border shadow-none'
                },
                buttonsStyling: false
            });

            if (!check.isConfirmed) {
                return;
            }
        }

        $trigger.data('loading', true);
        $trigger.prop('disabled', true);

        $.ajax({
            url: $trigger.data('ajax'),
            type: 'POST',
            data: $trigger.data('post-data') || {}
        })
            .done((response) => {

                if (response?.message) {
                    toastr.success(response.message);
                }

                const callback = $trigger.data('success');

                if (callback && typeof window[callback] === 'function') {
                    window[callback](response, $trigger);
                }

                const redirect = $trigger.data('redirect');

                if (redirect) {
                    location.href = redirect;
                    return;
                }

                if ($trigger.data('reload')) {
                    location.reload();
                }
            })
            .fail((xhr) => {

                toastr.error(
                    xhr.responseJSON?.message ||
                    'Something went wrong!'
                );

            })
            .always(() => {

                $trigger.data('loading', false);
                $trigger.prop('disabled', false);

            });
    });
};